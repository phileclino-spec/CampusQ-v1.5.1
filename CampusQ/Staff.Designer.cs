namespace CampusQ
{
    partial class Staff
    {
        private System.ComponentModel.IContainer components = null;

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
            components = new System.ComponentModel.Container();
            comboBoxService = new ComboBox();
            labelService = new Label();
            buttonRefresh = new Button();
            buttonServeNext = new Button();
            labelTotal = new Label();
            dataGridViewQueue = new DataGridView();
            trayIcon = new NotifyIcon(components);
            btn_service = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewQueue).BeginInit();
            SuspendLayout();
            // 
            // comboBoxService
            // 
            comboBoxService.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxService.FormattingEnabled = true;
            comboBoxService.Location = new Point(186, 88);
            comboBoxService.Margin = new Padding(3, 4, 3, 4);
            comboBoxService.Name = "comboBoxService";
            comboBoxService.Size = new Size(138, 28);
            comboBoxService.TabIndex = 0;
            // 
            // labelService
            // 
            labelService.AutoSize = true;
            labelService.BackColor = Color.Transparent;
            labelService.Location = new Point(14, 20);
            labelService.Name = "labelService";
            labelService.Size = new Size(0, 20);
            labelService.TabIndex = 1;
            // 
            // buttonRefresh
            // 
            buttonRefresh.BackColor = Color.Transparent;
            buttonRefresh.BackgroundImageLayout = ImageLayout.None;
            buttonRefresh.FlatAppearance.BorderColor = Color.Black;
            buttonRefresh.FlatAppearance.BorderSize = 0;
            buttonRefresh.FlatStyle = FlatStyle.Popup;
            buttonRefresh.Location = new Point(520, 75);
            buttonRefresh.Margin = new Padding(3, 4, 3, 4);
            buttonRefresh.Name = "buttonRefresh";
            buttonRefresh.Size = new Size(134, 44);
            buttonRefresh.TabIndex = 2;
            buttonRefresh.UseVisualStyleBackColor = false;
            // 
            // buttonServeNext
            // 
            buttonServeNext.BackColor = Color.Transparent;
            buttonServeNext.FlatAppearance.BorderSize = 0;
            buttonServeNext.FlatStyle = FlatStyle.Popup;
            buttonServeNext.Location = new Point(671, 75);
            buttonServeNext.Margin = new Padding(3, 4, 3, 4);
            buttonServeNext.Name = "buttonServeNext";
            buttonServeNext.Size = new Size(111, 44);
            buttonServeNext.TabIndex = 3;
            buttonServeNext.UseVisualStyleBackColor = false;
            // 
            // labelTotal
            // 
            labelTotal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelTotal.AutoSize = true;
            labelTotal.BackColor = Color.Transparent;
            labelTotal.Location = new Point(936, 20);
            labelTotal.Name = "labelTotal";
            labelTotal.Size = new Size(57, 20);
            labelTotal.TabIndex = 4;
            labelTotal.Text = "Total: 1";
            // 
            // dataGridViewQueue
            // 
            dataGridViewQueue.AllowUserToAddRows = false;
            dataGridViewQueue.AllowUserToDeleteRows = false;
            dataGridViewQueue.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewQueue.BackgroundColor = SystemColors.Control;
            dataGridViewQueue.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewQueue.Location = new Point(97, 180);
            dataGridViewQueue.Margin = new Padding(3, 4, 3, 4);
            dataGridViewQueue.Name = "dataGridViewQueue";
            dataGridViewQueue.ReadOnly = true;
            dataGridViewQueue.RowHeadersWidth = 62;
            dataGridViewQueue.Size = new Size(545, 468);
            dataGridViewQueue.TabIndex = 5;
            dataGridViewQueue.CellContentClick += dataGridViewQueue_CellContentClick;
            // 
            // trayIcon
            // 
            trayIcon.Text = "CampusQ Staff Dashboard";
            trayIcon.MouseDoubleClick += trayIcon_MouseDoubleClick;
            // 
            // btn_service
            // 
            btn_service.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btn_service.BackColor = Color.Transparent;
            btn_service.FlatAppearance.BorderSize = 0;
            btn_service.FlatStyle = FlatStyle.Popup;
            btn_service.Location = new Point(800, 75);
            btn_service.Margin = new Padding(3, 4, 3, 4);
            btn_service.Name = "btn_service";
            btn_service.Size = new Size(109, 44);
            btn_service.TabIndex = 6;
            btn_service.UseVisualStyleBackColor = false;
            btn_service.Click += btn_service_Click;
            // 
            // Staff
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.staff_reg_bg;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1032, 684);
            Controls.Add(btn_service);
            Controls.Add(dataGridViewQueue);
            Controls.Add(labelTotal);
            Controls.Add(buttonServeNext);
            Controls.Add(buttonRefresh);
            Controls.Add(labelService);
            Controls.Add(comboBoxService);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Staff";
            Text = "Staff Dashboard";
            Load += Staff_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewQueue).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ComboBox comboBoxService;
        private System.Windows.Forms.Label labelService;
        private System.Windows.Forms.Button buttonRefresh;
        private System.Windows.Forms.Button buttonServeNext;
        private System.Windows.Forms.Label labelTotal;
        private DataGridView dataGridViewQueue;
        private NotifyIcon trayIcon;
        private Button btn_service;
    }
}