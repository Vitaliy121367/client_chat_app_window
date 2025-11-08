namespace client_chat_app_window
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.button_name = new System.Windows.Forms.Button();
            this.textBox_name = new System.Windows.Forms.TextBox();
            this.label_message = new System.Windows.Forms.Label();
            this.button_SendMessage = new System.Windows.Forms.Button();
            this.textBox_SendMessage = new System.Windows.Forms.TextBox();
            this.button_quit = new System.Windows.Forms.Button();
            this.button_personally = new System.Windows.Forms.Button();
            this.textBox_personally_name = new System.Windows.Forms.TextBox();
            this.textBox_personally_message = new System.Windows.Forms.TextBox();
            this.label_users = new System.Windows.Forms.Label();
            this.pbVideoPlayer = new System.Windows.Forms.PictureBox();
            this.btnOn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pbVideoPlayer)).BeginInit();
            this.SuspendLayout();
            // 
            // button_name
            // 
            this.button_name.Location = new System.Drawing.Point(16, 15);
            this.button_name.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_name.Name = "button_name";
            this.button_name.Size = new System.Drawing.Size(151, 50);
            this.button_name.TabIndex = 0;
            this.button_name.Text = "Name";
            this.button_name.UseVisualStyleBackColor = true;
            this.button_name.Click += new System.EventHandler(this.button_name_Click);
            // 
            // textBox_name
            // 
            this.textBox_name.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBox_name.Location = new System.Drawing.Point(195, 18);
            this.textBox_name.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBox_name.Name = "textBox_name";
            this.textBox_name.Size = new System.Drawing.Size(216, 46);
            this.textBox_name.TabIndex = 1;
            // 
            // label_message
            // 
            this.label_message.AutoSize = true;
            this.label_message.Location = new System.Drawing.Point(16, 233);
            this.label_message.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_message.Name = "label_message";
            this.label_message.Size = new System.Drawing.Size(101, 16);
            this.label_message.TabIndex = 2;
            this.label_message.Text = "label_message";
            this.label_message.Click += new System.EventHandler(this.label_message_Click);
            // 
            // button_SendMessage
            // 
            this.button_SendMessage.Location = new System.Drawing.Point(16, 91);
            this.button_SendMessage.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_SendMessage.Name = "button_SendMessage";
            this.button_SendMessage.Size = new System.Drawing.Size(151, 50);
            this.button_SendMessage.TabIndex = 3;
            this.button_SendMessage.Text = "SendMessage";
            this.button_SendMessage.UseVisualStyleBackColor = true;
            this.button_SendMessage.Click += new System.EventHandler(this.button_SendMessage_Click);
            // 
            // textBox_SendMessage
            // 
            this.textBox_SendMessage.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBox_SendMessage.Location = new System.Drawing.Point(195, 91);
            this.textBox_SendMessage.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBox_SendMessage.Name = "textBox_SendMessage";
            this.textBox_SendMessage.Size = new System.Drawing.Size(216, 46);
            this.textBox_SendMessage.TabIndex = 4;
            // 
            // button_quit
            // 
            this.button_quit.Location = new System.Drawing.Point(441, 15);
            this.button_quit.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_quit.Name = "button_quit";
            this.button_quit.Size = new System.Drawing.Size(151, 50);
            this.button_quit.TabIndex = 5;
            this.button_quit.Text = "Quit";
            this.button_quit.UseVisualStyleBackColor = true;
            this.button_quit.Click += new System.EventHandler(this.button_quit_Click);
            // 
            // button_personally
            // 
            this.button_personally.Location = new System.Drawing.Point(16, 164);
            this.button_personally.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_personally.Name = "button_personally";
            this.button_personally.Size = new System.Drawing.Size(151, 50);
            this.button_personally.TabIndex = 6;
            this.button_personally.Text = "Personally";
            this.button_personally.UseVisualStyleBackColor = true;
            this.button_personally.Click += new System.EventHandler(this.button_personally_Click);
            // 
            // textBox_personally_name
            // 
            this.textBox_personally_name.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBox_personally_name.Location = new System.Drawing.Point(195, 167);
            this.textBox_personally_name.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBox_personally_name.Name = "textBox_personally_name";
            this.textBox_personally_name.Size = new System.Drawing.Size(132, 46);
            this.textBox_personally_name.TabIndex = 7;
            // 
            // textBox_personally_message
            // 
            this.textBox_personally_message.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBox_personally_message.Location = new System.Drawing.Point(375, 167);
            this.textBox_personally_message.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBox_personally_message.Name = "textBox_personally_message";
            this.textBox_personally_message.Size = new System.Drawing.Size(216, 46);
            this.textBox_personally_message.TabIndex = 8;
            // 
            // label_users
            // 
            this.label_users.AutoSize = true;
            this.label_users.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label_users.Location = new System.Drawing.Point(619, 26);
            this.label_users.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_users.Name = "label_users";
            this.label_users.Size = new System.Drawing.Size(60, 25);
            this.label_users.TabIndex = 10;
            this.label_users.Text = "users";
            // 
            // pbVideoPlayer
            // 
            this.pbVideoPlayer.Location = new System.Drawing.Point(624, 233);
            this.pbVideoPlayer.Name = "pbVideoPlayer";
            this.pbVideoPlayer.Size = new System.Drawing.Size(353, 309);
            this.pbVideoPlayer.TabIndex = 11;
            this.pbVideoPlayer.TabStop = false;
            // 
            // btnOn
            // 
            this.btnOn.Location = new System.Drawing.Point(758, 164);
            this.btnOn.Name = "btnOn";
            this.btnOn.Size = new System.Drawing.Size(111, 47);
            this.btnOn.TabIndex = 12;
            this.btnOn.Text = "btnOn";
            this.btnOn.UseVisualStyleBackColor = true;
            this.btnOn.Click += new System.EventHandler(this.btnOn_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(989, 554);
            this.Controls.Add(this.btnOn);
            this.Controls.Add(this.pbVideoPlayer);
            this.Controls.Add(this.label_users);
            this.Controls.Add(this.textBox_personally_message);
            this.Controls.Add(this.textBox_personally_name);
            this.Controls.Add(this.button_personally);
            this.Controls.Add(this.button_quit);
            this.Controls.Add(this.textBox_SendMessage);
            this.Controls.Add(this.button_SendMessage);
            this.Controls.Add(this.label_message);
            this.Controls.Add(this.textBox_name);
            this.Controls.Add(this.button_name);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Form1";
            this.Text = "Client";
            ((System.ComponentModel.ISupportInitialize)(this.pbVideoPlayer)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button_name;
        private System.Windows.Forms.TextBox textBox_name;
        private System.Windows.Forms.Label label_message;
        private System.Windows.Forms.Button button_SendMessage;
        private System.Windows.Forms.TextBox textBox_SendMessage;
        private System.Windows.Forms.Button button_quit;
        private System.Windows.Forms.Button button_personally;
        private System.Windows.Forms.TextBox textBox_personally_name;
        private System.Windows.Forms.TextBox textBox_personally_message;
        private System.Windows.Forms.Label label_users;
        private System.Windows.Forms.PictureBox pbVideoPlayer;
        private System.Windows.Forms.Button btnOn;
    }
}

