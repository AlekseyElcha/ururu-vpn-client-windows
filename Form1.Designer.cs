namespace ururu_vpn_client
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.btnUpdateSubscription = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbServers = new System.Windows.Forms.ComboBox();
            this.btnToggle = new System.Windows.Forms.Button();
            this.lblInbounds = new System.Windows.Forms.Label();
            this.lblSubLink = new System.Windows.Forms.Label();
            this.btnEditSub = new System.Windows.Forms.Button();
            this.notifyIcon = new System.Windows.Forms.NotifyIcon(this.components);
            this.SuspendLayout();
            // 
            // btnUpdateSubscription
            // 
            this.btnUpdateSubscription.BackColor = System.Drawing.Color.Transparent;
            this.btnUpdateSubscription.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdateSubscription.Font = new System.Drawing.Font("Segoe UI", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateSubscription.Location = new System.Drawing.Point(457, 16);
            this.btnUpdateSubscription.Name = "btnUpdateSubscription";
            this.btnUpdateSubscription.Size = new System.Drawing.Size(65, 67);
            this.btnUpdateSubscription.TabIndex = 0;
            this.btnUpdateSubscription.Text = "🗘";
            this.btnUpdateSubscription.UseVisualStyleBackColor = false;
            this.btnUpdateSubscription.Click += new System.EventHandler(this.btnUpdateSubscription_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.Location = new System.Drawing.Point(30, 339);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(90, 23);
            this.lblStatus.TabIndex = 2;
            this.lblStatus.Text = "УруруVPN";
            // 
            // cmbServers
            // 
            this.cmbServers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cmbServers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbServers.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbServers.FormattingEnabled = true;
            this.cmbServers.Location = new System.Drawing.Point(116, 29);
            this.cmbServers.Name = "cmbServers";
            this.cmbServers.Size = new System.Drawing.Size(335, 39);
            this.cmbServers.TabIndex = 3;
            // 
            // btnToggle
            // 
            this.btnToggle.BackColor = System.Drawing.Color.LemonChiffon;
            this.btnToggle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToggle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnToggle.Location = new System.Drawing.Point(96, 251);
            this.btnToggle.Name = "btnToggle";
            this.btnToggle.Size = new System.Drawing.Size(343, 75);
            this.btnToggle.TabIndex = 4;
            this.btnToggle.Text = "Подключиться";
            this.btnToggle.UseVisualStyleBackColor = false;
            this.btnToggle.Click += new System.EventHandler(this.btnToggle_Click);
            // 
            // lblInbounds
            // 
            this.lblInbounds.AutoSize = true;
            this.lblInbounds.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInbounds.Location = new System.Drawing.Point(17, 32);
            this.lblInbounds.Name = "lblInbounds";
            this.lblInbounds.Size = new System.Drawing.Size(98, 28);
            this.lblInbounds.TabIndex = 6;
            this.lblInbounds.Text = "Инбаунд";
            // 
            // lblSubLink
            // 
            this.lblSubLink.AutoSize = true;
            this.lblSubLink.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubLink.Location = new System.Drawing.Point(11, 16);
            this.lblSubLink.Name = "lblSubLink";
            this.lblSubLink.Size = new System.Drawing.Size(0, 20);
            this.lblSubLink.TabIndex = 7;
            // 
            // btnEditSub
            // 
            this.btnEditSub.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEditSub.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditSub.Location = new System.Drawing.Point(140, 198);
            this.btnEditSub.Name = "btnEditSub";
            this.btnEditSub.Size = new System.Drawing.Size(269, 37);
            this.btnEditSub.TabIndex = 8;
            this.btnEditSub.Text = "Редактировать подписку";
            this.btnEditSub.UseVisualStyleBackColor = true;
            this.btnEditSub.Click += new System.EventHandler(this.btnEditSub_Click);
            // 
            // notifyIcon
            // 
            this.notifyIcon.Text = "notifyIcon";
            this.notifyIcon.Visible = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.LightSteelBlue;
            this.ClientSize = new System.Drawing.Size(534, 370);
            this.Controls.Add(this.btnEditSub);
            this.Controls.Add(this.lblSubLink);
            this.Controls.Add(this.lblInbounds);
            this.Controls.Add(this.btnToggle);
            this.Controls.Add(this.cmbServers);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnUpdateSubscription);
            this.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "УруруVPN";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnUpdateSubscription;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbServers;
        private System.Windows.Forms.Button btnToggle;
        private System.Windows.Forms.Label lblInbounds;
        private System.Windows.Forms.Label lblSubLink;
        private System.Windows.Forms.Button btnEditSub;
        private System.Windows.Forms.NotifyIcon notifyIcon;
    }
}

