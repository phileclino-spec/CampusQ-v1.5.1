namespace CampusQ.MVP.Views
{
    partial class AdmissionView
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

        private ScottPlot.WinForms.FormsPlot _formsPlotAnalytics;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing &&
                (components != null))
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

            _formsPlotAnalytics =
                new ScottPlot.WinForms.FormsPlot();

            ((System.ComponentModel.ISupportInitialize)
                _dgvQueue).BeginInit();

            SuspendLayout();

            // ============================================================
            // SERVICE COMBOBOX
            // ============================================================

            _cmbService.DropDownStyle =
                ComboBoxStyle.DropDownList;

            _cmbService.Items.AddRange(
                new object[]
                {
                    "All",
                    "Window1",
                    "Window2"
                });

            _cmbService.Location =
                new Point(211, 96);

            _cmbService.Name =
                "_cmbService";

            _cmbService.Size =
                new Size(109, 23);

            _cmbService.TabIndex = 0;

            // ============================================================
            // SERVE NEXT BUTTON
            // ============================================================

            _btnServeNext.Location =
                new Point(774, 83);

            _btnServeNext.Name =
                "_btnServeNext";

            _btnServeNext.Size =
                new Size(95, 35);

            _btnServeNext.TabIndex = 1;

            _btnServeNext.Text =
                "Serve Next";

            _btnServeNext.UseVisualStyleBackColor =
                true;

            // ============================================================
            // REFRESH BUTTON
            // ============================================================

            _btnRefresh.Location =
                new Point(602, 83);

            _btnRefresh.Name =
                "_btnRefresh";

            _btnRefresh.Size =
                new Size(119, 35);

            _btnRefresh.TabIndex = 2;

            _btnRefresh.Text =
                "Refresh";

            _btnRefresh.UseVisualStyleBackColor =
                true;

            // ============================================================
            // SERVICE WINDOW BUTTON
            // ============================================================

            _btnServiceWindow.Location =
                new Point(912, 83);

            _btnServiceWindow.Name =
                "_btnServiceWindow";

            _btnServiceWindow.Size =
                new Size(106, 35);

            _btnServiceWindow.TabIndex = 3;

            _btnServiceWindow.Text =
                "Service Window";

            _btnServiceWindow.UseVisualStyleBackColor =
                true;

            // ============================================================
            // LIVE QUEUE DATAGRIDVIEW
            // ============================================================

            _dgvQueue.AllowUserToAddRows =
                false;

            _dgvQueue.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            _dgvQueue.AutoGenerateColumns =
                false;

            _dgvQueue.Location =
                new Point(117, 145);

            _dgvQueue.Name =
                "_dgvQueue";

            _dgvQueue.ReadOnly =
                true;

            _dgvQueue.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            _dgvQueue.Size =
                new Size(604, 555);

            _dgvQueue.TabIndex = 4;

            // Ticket column
            _dgvQueue.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName =
                        "TicketLabel",

                    HeaderText =
                        "Ticket",

                    Width = 80
                });

            // Purpose column
            _dgvQueue.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName =
                        "Purpose",

                    HeaderText =
                        "Purpose",

                    Width = 150
                });

            // Service column
            _dgvQueue.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName =
                        "Service",

                    HeaderText =
                        "Service",

                    Width = 120
                });

            // Time Added column
            var timeCol =
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName =
                        "TimeAdded",

                    HeaderText =
                        "Time Added",

                    Width = 150
                };

            timeCol.DefaultCellStyle.Format =
                "g";

            _dgvQueue.Columns.Add(
                timeCol);

            // ============================================================
            // QUEUE ANALYTICS - SCOTTPLOT
            // ============================================================

            _formsPlotAnalytics.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Right;

            _formsPlotAnalytics.Location =
                new Point(760, 155);

            _formsPlotAnalytics.Name =
                "_formsPlotAnalytics";

            _formsPlotAnalytics.Size =
                new Size(360, 250);

            _formsPlotAnalytics.TabIndex = 5;

            // ============================================================
            // ADMISSION VIEW
            // ============================================================

            BackgroundImage =
                Properties.Resources.staff_reg_bg;

            BackgroundImageLayout =
                ImageLayout.Stretch;

            ClientSize =
                new Size(1168, 722);

            Controls.Add(
                _formsPlotAnalytics);

            Controls.Add(
                _cmbService);

            Controls.Add(
                _btnServeNext);

            Controls.Add(
                _btnRefresh);

            Controls.Add(
                _btnServiceWindow);

            Controls.Add(
                _dgvQueue);

            Name =
                "AdmissionView";

            StartPosition =
                FormStartPosition.CenterScreen;

            Text =
                "Admission Queue";

            ((System.ComponentModel.ISupportInitialize)
                _dgvQueue).EndInit();

            ResumeLayout(false);
        }

        #endregion
    }
}