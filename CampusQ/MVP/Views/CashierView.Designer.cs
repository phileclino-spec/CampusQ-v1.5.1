namespace CampusQ.MVP.Views
{
    partial class CashierView
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private DataGridView _dgvQueue;
        private ComboBox _cmbService;
        private Button _btnServeNext;
        private Button _btnRefresh;
        private Button _btnServiceWindow;

        private Label lblQueueAnalytics;
        private Label lblCustomersServed;

        private ScottPlot.WinForms.FormsPlot formsPlot1;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            _cmbService = new ComboBox();
            _btnServeNext = new Button();
            _btnRefresh = new Button();
            _btnServiceWindow = new Button();
            _dgvQueue = new DataGridView();
            lblQueueAnalytics = new Label();
            lblCustomersServed = new Label();
            formsPlot1 = new ScottPlot.WinForms.FormsPlot();
            ((System.ComponentModel.ISupportInitialize)_dgvQueue).BeginInit();
            SuspendLayout();
            // 
            // _cmbService
            // 
            _cmbService.Anchor = AnchorStyles.None;
            _cmbService.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbService.FormattingEnabled = true;
            _cmbService.Items.AddRange(new object[] { "All", "Window1", "Window2", "Window3", "Window4" });
            _cmbService.Location = new Point(186, 88);
            _cmbService.Name = "_cmbService";
            _cmbService.Size = new Size(138, 23);
            _cmbService.TabIndex = 0;
            // 
            // _btnServeNext
            // 
            _btnServeNext.Anchor = AnchorStyles.None;
            _btnServeNext.Location = new Point(671, 75);
            _btnServeNext.Name = "_btnServeNext";
            _btnServeNext.Size = new Size(111, 44);
            _btnServeNext.TabIndex = 2;
            _btnServeNext.Text = "Serve Next";
            _btnServeNext.UseVisualStyleBackColor = true;
            // 
            // _btnRefresh
            // 
            _btnRefresh.Anchor = AnchorStyles.None;
            _btnRefresh.Location = new Point(520, 75);
            _btnRefresh.Name = "_btnRefresh";
            _btnRefresh.Size = new Size(134, 44);
            _btnRefresh.TabIndex = 1;
            _btnRefresh.Text = "Refresh";
            _btnRefresh.UseVisualStyleBackColor = true;
            // 
            // _btnServiceWindow
            // 
            _btnServiceWindow.Anchor = AnchorStyles.None;
            _btnServiceWindow.Location = new Point(800, 75);
            _btnServiceWindow.Name = "_btnServiceWindow";
            _btnServiceWindow.Size = new Size(109, 44);
            _btnServiceWindow.TabIndex = 3;
            _btnServiceWindow.Text = "Service";
            _btnServiceWindow.UseVisualStyleBackColor = true;
            // 
            // _dgvQueue
            // 
            _dgvQueue.AllowUserToAddRows = false;
            _dgvQueue.AllowUserToDeleteRows = false;
            _dgvQueue.AllowUserToResizeColumns = false;
            _dgvQueue.AllowUserToResizeRows = false;
            _dgvQueue.Anchor = AnchorStyles.None;
            _dgvQueue.BackgroundColor = Color.DarkGray;
            _dgvQueue.ColumnHeadersHeight = 29;
            _dgvQueue.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            _dgvQueue.Location = new Point(91, 172);
            _dgvQueue.Name = "_dgvQueue";
            _dgvQueue.ReadOnly = true;
            _dgvQueue.RowHeadersWidth = 51;
            _dgvQueue.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _dgvQueue.Size = new Size(545, 468);
            _dgvQueue.TabIndex = 4;
            // 
            // lblQueueAnalytics
            // 
            lblQueueAnalytics.Anchor = AnchorStyles.None;
            lblQueueAnalytics.AutoSize = true;
            lblQueueAnalytics.BackColor = Color.Transparent;
            lblQueueAnalytics.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblQueueAnalytics.ForeColor = Color.FromArgb(25, 125, 60);
            lblQueueAnalytics.Location = new Point(700, 149);
            lblQueueAnalytics.Name = "lblQueueAnalytics";
            lblQueueAnalytics.Size = new Size(153, 21);
            lblQueueAnalytics.TabIndex = 5;
            lblQueueAnalytics.Text = "QUEUE ANALYTICS";
            // 
            // lblCustomersServed
            // 
            lblCustomersServed.Anchor = AnchorStyles.None;
            lblCustomersServed.AutoSize = true;
            lblCustomersServed.BackColor = Color.Transparent;
            lblCustomersServed.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCustomersServed.ForeColor = Color.FromArgb(35, 55, 45);
            lblCustomersServed.Location = new Point(762, 172);
            lblCustomersServed.Name = "lblCustomersServed";
            lblCustomersServed.Size = new Size(131, 19);
            lblCustomersServed.TabIndex = 6;
            lblCustomersServed.Text = "Customers Served";
            // 
            // formsPlot1
            // 
            formsPlot1.Anchor = AnchorStyles.None;
            formsPlot1.BackColor = Color.White;
            formsPlot1.Location = new Point(700, 194);
            formsPlot1.Name = "formsPlot1";
            formsPlot1.Size = new Size(250, 190);
            formsPlot1.TabIndex = 7;
            // 
            // CashierView
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1032, 684);
            Controls.Add(formsPlot1);
            Controls.Add(lblCustomersServed);
            Controls.Add(lblQueueAnalytics);
            Controls.Add(_cmbService);
            Controls.Add(_btnServeNext);
            Controls.Add(_btnRefresh);
            Controls.Add(_btnServiceWindow);
            Controls.Add(_dgvQueue);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "CashierView";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cashier - Staff";
            Load += CashierView_Load;
            ((System.ComponentModel.ISupportInitialize)_dgvQueue).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}