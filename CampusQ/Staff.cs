using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

using CampusQ.MVP.Presenters;
using CampusQ.MVP.Views;
using CampusQ.MVP.Models;

namespace CampusQ
{
    public partial class Staff : Form, IStaffView
    {
        private readonly StaffPresenter _presenter;

        private BindingList<QueueEntry>? currentView;

        // =========================================================
        // ANALYTICS GRAPH PANEL
        // =========================================================

        private Panel panelQueueAnalytics;

        // =========================================================
        // CONSTRUCTOR
        // =========================================================

        public Staff()
        {
            InitializeComponent();

            InitializeStaffControls();

            _presenter =
                new StaffPresenter(this);

            // Create custom analytics graph
            CreateAnalyticsPanel();

            // Draw initial graph
            UpdateQueueAnalytics();
        }

        // =========================================================
        // QUEUE
        // =========================================================

        public void AddToQueue(
            string purpose,
            string service)
        {
            _presenter.AddToQueue(
                purpose,
                service);
        }

        // =========================================================
        // INITIALIZE STAFF CONTROLS
        // =========================================================

        private void InitializeStaffControls()
        {
            // =====================================================
            // SERVICE WINDOWS
            // =====================================================

            if (comboBoxService.Items.Count == 0)
            {
                comboBoxService.Items.AddRange(
                    new object[]
                    {
                        "Registrar - W1",
                        "Registrar - W2"
                    });
            }

            if (comboBoxService.Items.Count > 0 &&
                comboBoxService.SelectedIndex < 0)
            {
                comboBoxService.SelectedIndex = 0;
            }

            comboBoxService.SelectedIndexChanged +=
                ComboBoxService_SelectedIndexChanged;

            buttonRefresh.Click +=
                ButtonRefresh_Click;

            buttonServeNext.Click +=
                ButtonServeNext_Click;

            // =====================================================
            // DATA GRID
            // =====================================================

            dataGridViewQueue.AutoGenerateColumns =
                false;

            dataGridViewQueue.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dataGridViewQueue.MultiSelect =
                false;

            dataGridViewQueue.AllowUserToAddRows =
                false;

            dataGridViewQueue.ReadOnly =
                true;

            dataGridViewQueue.Columns.Clear();

            // Ticket
            dataGridViewQueue.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName =
                        nameof(
                            QueueEntry.TicketLabel),

                    HeaderText =
                        "Ticket",

                    Width = 80
                });

            // Purpose
            dataGridViewQueue.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName =
                        nameof(
                            QueueEntry.Purpose),

                    HeaderText =
                        "Purpose",

                    Width = 200
                });

            // Service
            dataGridViewQueue.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName =
                        nameof(
                            QueueEntry.Service),

                    HeaderText =
                        "Service",

                    Width = 120
                });

            // Time Added
            dataGridViewQueue.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName =
                        nameof(
                            QueueEntry.TimeAdded),

                    HeaderText =
                        "Added",

                    Width = 150,

                    DefaultCellStyle =
                    {
                        Format = "g"
                    }
                });
        }

        // =========================================================
        // FILTER
        // =========================================================

        private void ApplyFilter()
        {
            // Filtering is handled by StaffPresenter.
        }

        // =========================================================
        // SERVICE COMBO BOX
        // =========================================================

        private void ComboBoxService_SelectedIndexChanged(
            object? sender,
            EventArgs e)
        {
            _presenter?.RefreshQueueView();

            UpdateQueueAnalytics();
        }

        // =========================================================
        // REFRESH
        // =========================================================

        private void ButtonRefresh_Click(
            object? sender,
            EventArgs e)
        {
            _presenter?.RefreshQueueView();

            UpdateQueueAnalytics();
        }

        // =========================================================
        // SERVE NEXT
        // =========================================================

        private void ButtonServeNext_Click(
            object? sender,
            EventArgs e)
        {
            _presenter?.ServeNext();

            UpdateQueueAnalytics();
        }

        // =========================================================
        // BIND QUEUE
        // =========================================================

        public void BindQueue(
            BindingList<QueueEntry> view)
        {
            currentView =
                view;

            dataGridViewQueue.DataSource =
                currentView;

            labelTotal.Text =
                $"Total: {currentView.Count}";

            // Update graph
            UpdateQueueAnalytics();
        }

        // =========================================================
        // SELECTED SERVICE
        // =========================================================

        public string SelectedService =>
            (comboBoxService.SelectedItem as string)
            ?? "All";

        // =========================================================
        // MESSAGE
        // =========================================================

        public void ShowMessage(
            string text,
            string caption,
            MessageBoxIcon icon)
        {
            MessageBox.Show(
                text,
                caption,
                MessageBoxButtons.OK,
                icon);
        }

        // =========================================================
        // SET SELECTED SERVICE
        // =========================================================

        public void SetSelectedService(
            string service)
        {
            if (string.IsNullOrWhiteSpace(service))
                return;

            if (string.Equals(
                    service,
                    "Registrar",
                    StringComparison.OrdinalIgnoreCase))
            {
                SelectComboBoxItem(
                    "Registrar - W1");

                return;
            }

            SelectComboBoxItem(service);
        }

        // =========================================================
        // SELECT COMBO BOX ITEM
        // =========================================================

        private void SelectComboBoxItem(
            string item)
        {
            for (int i = 0;
                 i < comboBoxService.Items.Count;
                 i++)
            {
                if (string.Equals(
                        comboBoxService.Items[i]?.ToString(),
                        item,
                        StringComparison.OrdinalIgnoreCase))
                {
                    comboBoxService.SelectedIndex =
                        i;

                    return;
                }
            }

            comboBoxService.Items.Add(item);

            comboBoxService.SelectedItem =
                item;
        }

        // =========================================================
        // CREATE ANALYTICS PANEL
        // =========================================================

        private void CreateAnalyticsPanel()
        {
            panelQueueAnalytics =
                new Panel();

            panelQueueAnalytics.Name =
                "panelQueueAnalytics";

            panelQueueAnalytics.BackColor =
                Color.White;

            panelQueueAnalytics.BorderStyle =
                BorderStyle.None;

            // Position
            panelQueueAnalytics.Location =
                new Point(
                    605,
                    155);

            panelQueueAnalytics.Size =
                new Size(
                    285,
                    125);

            panelQueueAnalytics.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Right;

            // Paint
            panelQueueAnalytics.Paint +=
                PanelQueueAnalytics_Paint;

            // Resize
            panelQueueAnalytics.Resize +=
                PanelQueueAnalytics_Resize;

            Controls.Add(
                panelQueueAnalytics);

            panelQueueAnalytics.BringToFront();
        }

        // =========================================================
        // UPDATE ANALYTICS
        // =========================================================

        private void UpdateQueueAnalytics()
        {
            if (panelQueueAnalytics == null)
                return;

            panelQueueAnalytics.Invalidate();
        }

        // =========================================================
        // GRAPH RESIZE
        // =========================================================

        private void PanelQueueAnalytics_Resize(
            object? sender,
            EventArgs e)
        {
            if (panelQueueAnalytics == null)
                return;

            panelQueueAnalytics.Invalidate();
        }

        // =========================================================
        // GRAPH PAINT
        // =========================================================

        private void PanelQueueAnalytics_Paint(
            object? sender,
            PaintEventArgs e)
        {
            if (panelQueueAnalytics == null)
                return;

            Graphics g =
                e.Graphics;

            g.SmoothingMode =
                SmoothingMode.AntiAlias;

            g.Clear(Color.White);

            // =====================================================
            // GET DATA FROM QUEUE HISTORY
            // =====================================================

            int[] values =
                _presenter.GetWeeklyQueueAnalytics();

            string[] labels =
            {
                "W1",
                "W2",
                "W3",
                "W4"
            };

            // =====================================================
            // PANEL SIZE
            // =====================================================

            int panelWidth =
                panelQueueAnalytics.Width;

            int panelHeight =
                panelQueueAnalytics.Height;

            if (panelWidth <= 0 ||
                panelHeight <= 0)
            {
                return;
            }

            // =====================================================
            // GRAPH MARGINS
            // =====================================================

            int leftMargin = 35;
            int rightMargin = 10;
            int topMargin = 25;
            int bottomMargin = 25;

            int graphWidth =
                panelWidth -
                leftMargin -
                rightMargin;

            int graphHeight =
                panelHeight -
                topMargin -
                bottomMargin;

            if (graphWidth <= 0 ||
                graphHeight <= 0)
            {
                return;
            }

            // =====================================================
            // TITLE
            // =====================================================

            using Font titleFont =
                new Font(
                    "Segoe UI",
                    8.5f,
                    FontStyle.Bold);

            using Brush titleBrush =
                new SolidBrush(
                    Color.FromArgb(
                        40,
                        40,
                        40));

            g.DrawString(
                "Weekly Queue Volume",
                titleFont,
                titleBrush,
                leftMargin,
                3);

            // =====================================================
            // MAXIMUM VALUE
            // =====================================================

            int maxValue =
                values.Length > 0
                    ? values.Max()
                    : 0;

            if (maxValue <= 0)
                maxValue = 1;

            // =====================================================
            // GRAPH SCALE
            // =====================================================

            int graphMax;

            if (maxValue <= 5)
            {
                graphMax = 5;
            }
            else if (maxValue <= 10)
            {
                graphMax = 10;
            }
            else if (maxValue <= 20)
            {
                graphMax = 20;
            }
            else if (maxValue <= 50)
            {
                graphMax =
                    ((maxValue + 4) / 5) * 5;
            }
            else
            {
                graphMax =
                    ((maxValue + 9) / 10) * 10;
            }

            // =====================================================
            // GRID
            // =====================================================

            using Pen gridPen =
                new Pen(
                    Color.FromArgb(
                        225,
                        225,
                        225),
                    1);

            using Font axisFont =
                new Font(
                    "Segoe UI",
                    7);

            using Brush axisBrush =
                new SolidBrush(
                    Color.Gray);

            int gridCount = 4;

            for (int i = 0;
                 i <= gridCount;
                 i++)
            {
                float y =
                    topMargin +
                    graphHeight -
                    (
                        graphHeight *
                        i /
                        (float)gridCount
                    );

                // Horizontal line
                g.DrawLine(
                    gridPen,
                    leftMargin,
                    y,
                    panelWidth -
                    rightMargin,
                    y);

                // Y-axis value
                int gridValue =
                    graphMax *
                    i /
                    gridCount;

                string gridText =
                    gridValue.ToString();

                SizeF gridTextSize =
                    g.MeasureString(
                        gridText,
                        axisFont);

                g.DrawString(
                    gridText,
                    axisFont,
                    axisBrush,
                    leftMargin -
                    gridTextSize.Width -
                    5,
                    y -
                    gridTextSize.Height / 2);
            }

            // =====================================================
            // BAR SETTINGS
            // =====================================================

            int barCount =
                values.Length;

            int spacing = 15;

            int availableWidth =
                graphWidth -
                (
                    spacing *
                    (barCount + 1)
                );

            int barWidth =
                availableWidth /
                barCount;

            if (barWidth < 10)
                barWidth = 10;

            // =====================================================
            // BAR STYLE
            // =====================================================

            using Brush barBrush =
                new SolidBrush(
                    Color.FromArgb(
                        46,
                        160,
                        67));

            using Font valueFont =
                new Font(
                    "Segoe UI",
                    7.5f,
                    FontStyle.Bold);

            using Font labelFont =
                new Font(
                    "Segoe UI",
                    8,
                    FontStyle.Bold);

            // =====================================================
            // DRAW BARS
            // =====================================================

            for (int i = 0;
                 i < barCount;
                 i++)
            {
                int value =
                    values[i];

                float percentage =
                    value /
                    (float)graphMax;

                int barHeight =
                    (int)
                    (
                        percentage *
                        graphHeight
                    );

                int x =
                    leftMargin +
                    spacing +
                    (
                        i *
                        (
                            barWidth +
                            spacing
                        )
                    );

                int y =
                    topMargin +
                    graphHeight -
                    barHeight;

                // =================================================
                // BAR
                // =================================================

                if (barHeight > 0)
                {
                    g.FillRectangle(
                        barBrush,
                        x,
                        y,
                        barWidth,
                        barHeight);
                }

                // =================================================
                // VALUE ABOVE BAR
                // =================================================

                string valueText =
                    value.ToString();

                SizeF valueSize =
                    g.MeasureString(
                        valueText,
                        valueFont);

                float valueX =
                    x +
                    (
                        barWidth -
                        valueSize.Width
                    ) / 2;

                float valueY =
                    y -
                    valueSize.Height -
                    2;

                g.DrawString(
                    valueText,
                    valueFont,
                    titleBrush,
                    valueX,
                    valueY);

                // =================================================
                // W1 / W2 / W3 / W4
                // =================================================

                SizeF labelSize =
                    g.MeasureString(
                        labels[i],
                        labelFont);

                float labelX =
                    x +
                    (
                        barWidth -
                        labelSize.Width
                    ) / 2;

                float labelY =
                    topMargin +
                    graphHeight +
                    5;

                g.DrawString(
                    labels[i],
                    labelFont,
                    titleBrush,
                    labelX,
                    labelY);
            }
        }

        // =========================================================
        // STAFF LOAD
        // =========================================================

        private void Staff_Load(
            object sender,
            EventArgs e)
        {
            UpdateQueueAnalytics();
        }

        // =========================================================
        // FORM CLOSING
        // =========================================================

        protected override void OnFormClosing(
            FormClosingEventArgs e)
        {
            trayIcon.Visible = false;

            base.OnFormClosing(e);
        }

        // =========================================================
        // FORM RESIZE
        // =========================================================

        protected override void OnResize(
            EventArgs e)
        {
            if (WindowState ==
                FormWindowState.Minimized)
            {
                Hide();

                trayIcon.Visible = true;

                trayIcon.BalloonTipTitle =
                    "CampusQ - Staff";

                trayIcon.BalloonTipText =
                    "The application is still running in the system tray.";

                trayIcon.ShowBalloonTip(1000);
            }

            base.OnResize(e);
        }

        // =========================================================
        // TRAY ICON DOUBLE CLICK
        // =========================================================

        private void trayIcon_MouseDoubleClick(
            object sender,
            MouseEventArgs e)
        {
            Show();

            WindowState =
                FormWindowState.Normal;

            trayIcon.Visible = false;

            Activate();
        }

        // =========================================================
        // SERVICE BUTTON
        // =========================================================

        private void btn_service_Click(
            object sender,
            EventArgs e)
        {
            _presenter.ServiceWindow();
        }

        // =========================================================
        // DATA GRID CLICK
        // =========================================================

        private void dataGridViewQueue_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
        }
    }
}