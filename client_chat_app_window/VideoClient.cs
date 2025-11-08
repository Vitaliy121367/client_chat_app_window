using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Windows.Forms;

namespace client_chat_app_window
{
    public class VideoClient
    {
        private PictureBox _playerPictureBox;
        private UdpClient _udpClient;
        private const int Port = 12345;
        private const string MulticastGroup = "239.0.0.222";
        private const int MaxPacketSize = 65000;
        private Thread _receiveThread;
        private List<byte> _imageBuffer = new List<byte>();
        private volatile bool onOff = false;

        public VideoClient(PictureBox playerPictureBox)
        {
            _playerPictureBox = playerPictureBox;

            _udpClient = new UdpClient();
            _udpClient.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
            _udpClient.ExclusiveAddressUse = false;
            _udpClient.Client.Bind(new IPEndPoint(IPAddress.Any, Port));
            _udpClient.JoinMulticastGroup(IPAddress.Parse(MulticastGroup));

            _receiveThread = new Thread(ReceiveVideo) { IsBackground = true };
            _receiveThread.Start();
        }

        private void ReceiveVideo()
        {
            try
            {
                UdpClient _udpClient = new UdpClient();
                _udpClient.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
                _udpClient.ExclusiveAddressUse = false;
                _udpClient.Client.Bind(new IPEndPoint(IPAddress.Any, Port));
                _udpClient.JoinMulticastGroup(IPAddress.Parse(MulticastGroup));


                IPEndPoint iPEndPoint = new IPEndPoint(IPAddress.Any, Port);

                while (onOff)
                {
                    try
                    {
                        byte[] packet = _udpClient.Receive(ref iPEndPoint);
                        if (packet.Length < 4) continue;

                        int packetIndex = BitConverter.ToInt32(packet, 0);
                        byte[] data = new byte[packet.Length - 4];
                        Buffer.BlockCopy(packet, 4, data, 0, data.Length);

                        if (packetIndex == 0)
                            _imageBuffer.Clear();

                        _imageBuffer.AddRange(data);

                        if (data.Length < MaxPacketSize)
                            ShowImage(_imageBuffer.ToArray());
                    }
                    catch (SocketException)
                    {
                        break;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Video receive error: {ex.Message}");
                    }
                }
            }
            finally
            {
                _udpClient?.Close();
            }
        }

        private void ShowImage(byte[] jpegData)
        {
            try
            {
                using (var ms = new MemoryStream(jpegData))
                {
                    var img = Image.FromStream(ms);
                    _playerPictureBox.Invoke((MethodInvoker)(() =>
                    {
                        _playerPictureBox.Image?.Dispose();
                        _playerPictureBox.Image = (Image)img.Clone();
                    }));
                }
            }
            catch { }
        }

        public void Start()
        {
            if (onOff) return;

            onOff = true;
            _receiveThread = new Thread(ReceiveVideo) { IsBackground = true };
            _receiveThread.Start();
        }

        public void Stop()
        {
            try
            {
                onOff = false;
                _udpClient?.Close();

                if (_receiveThread != null && _receiveThread.IsAlive)
                    _receiveThread.Join(500);

                _playerPictureBox.Invoke((MethodInvoker)(() =>
                {
                    _playerPictureBox.Image = null;
                }));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error stopping video: {ex.Message}");
            }
        }
    }
}
