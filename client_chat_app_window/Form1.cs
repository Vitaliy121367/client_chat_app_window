using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace client_chat_app_window
{

    public partial class Form1 : Form
    {
        private Client client;
        class Client
        {
            private string _name;
            private TcpClient _client;
            private NetworkStream _stream;
            private byte[] _buffer = new byte[1024];
            private Label _label;
            private Label _label_users;

            public Client(string name, string serverIp, int serverPort, Label label, Label label_users)
            {
                _name = string.IsNullOrEmpty(name) ? $"User{new Random().Next(100, 1000)}" : name;
                _client = new TcpClient(serverIp, serverPort);
                _stream = _client.GetStream();
                _label = label;
                _label_users = label_users;
            }
            public string GetName()
            {
                return _name;
            }
            public void Start()
            {

                byte[] nameBytes = Encoding.UTF8.GetBytes(_name);
                _stream.Write(nameBytes, 0, nameBytes.Length);

                Thread receiveThread = new Thread(ReceiveMessages);
                receiveThread.IsBackground = true;
                receiveThread.Start();
            }

            private void ReceiveMessages()
            {
                while (true)
                {
                    try
                    {
                        int bytesRead = _stream.Read(_buffer, 0, _buffer.Length);
                        if (bytesRead == 0) break;

                        string message = Encoding.UTF8.GetString(_buffer, 0, bytesRead);

                        if (message.StartsWith("Users connect:"))
                        {
                            _label_users.Text = message;
                        }
                        else
                        {
                            _label.Invoke((MethodInvoker)(() =>
                            {
                                _label.Text += "\n" + message;
                            }));
                        }
                        

                    }
                    catch
                    {
                        break;
                    }
                }
            }


            //--------------------------------
            public void SendMessage(string message)
            {
                if (string.IsNullOrEmpty(message)) return;

                byte[] messageBytes = Encoding.UTF8.GetBytes(message);
                _stream.Write(messageBytes, 0, messageBytes.Length);
            }

            public void Quit()
            {
                byte[] end = Encoding.UTF8.GetBytes($"exits chat goodbye");
                _stream.Write(end, 0, end.Length);
                _stream.Close();
                _client.Close();
            }
        }
        VideoClient videoClient;
        public Form1()
        {
            InitializeComponent();
            textBox_SendMessage.Enabled = false;
            button_quit.Enabled = false;
            button_SendMessage.Enabled = false;
            button_personally.Enabled = false;
            textBox_personally_name.Enabled = false;
            textBox_personally_message.Enabled = false;
            btnOn.Enabled = false;
            pbVideoPlayer.SizeMode = PictureBoxSizeMode.Zoom;
            videoClient = new VideoClient(pbVideoPlayer);
        }
        private void button_name_Click(object sender, EventArgs e)
        {
            string name = textBox_name.Text;
            client = new Client(name, "127.0.0.1", 8888, label_message, label_users);
            button_name.Enabled = false;
            textBox_name.Enabled = false;
            label_message.Text = client.GetName();

            textBox_SendMessage.Enabled = true;
            button_quit.Enabled = true;
            button_SendMessage.Enabled = true;
            button_personally.Enabled = true;
            textBox_personally_name.Enabled = true;
            textBox_personally_message.Enabled = true;

            btnOn.Enabled = true;
            client.Start();
            videoClient.Start();
        }

        private void label_message_Click(object sender, EventArgs e)
        {

        }

        private void button_quit_Click(object sender, EventArgs e)
        {
            textBox_SendMessage.Enabled = false;
            button_quit.Enabled = false;
            button_SendMessage.Enabled = false;
            button_personally.Enabled = false;
            textBox_personally_name.Enabled = false;
            textBox_personally_message.Enabled = false;
            btnOn.Enabled = false;

            button_name.Enabled = true;
            textBox_name.Enabled = true;

            client.Quit();
        }

        private void button_SendMessage_Click(object sender, EventArgs e)
        {
            client.SendMessage(textBox_SendMessage.Text);
            label_message.Text += "\n" + textBox_SendMessage.Text;
            textBox_SendMessage.Text = "";
        }

        private void button_personally_Click(object sender, EventArgs e)
        {
            client.SendMessage("/personally " + textBox_personally_name.Text + " " + textBox_personally_message.Text);
            textBox_personally_name.Text = "";
            textBox_personally_message.Text = "";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnOn_Click(object sender, EventArgs e)
        {
            client.SendMessage("/startVideo");
        }

    }
}
