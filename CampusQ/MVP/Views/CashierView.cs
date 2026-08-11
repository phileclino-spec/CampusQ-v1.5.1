using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

using CampusQ;
using CampusQ.MVP.Data;
using CampusQ.MVP.Models;
using CampusQ.MVP.Presenters;

namespace CampusQ.MVP.Views
{
    public partial class CashierView : Form, ICashierView
    {
        private readonly CashierPresenter _presenter;
        private BindingSource? _bindingSource;

        // Prevent unnecessary refresh during initial loading
        private bool _isLoading = false;

        // =========================================================
        // CONSTRUCTOR
        // =========================================================

        public CashierView()
        {
            InitializeComponent();

            // =====================================================
            // CREATE PRESENTER
            // =====================================================

            _presenter = new CashierPresenter(this);

            // =====================================================
            // SERVICE SELECTION
            // =====================================================

            _cmbService.SelectedIndexChanged +=
                CmbService_SelectedIndexChanged;

            // =====================================================
            // SERVE NEXT
            // =====================================================

            _btnServeNext.Click +=
                BtnServeNext_Click;

            // =====================================================
            // REFRESH
            // =====================================================

            _btnRefresh.Click +=
                BtnRefresh_Click;

            // =====================================================
            // SERVICE WINDOW
            // =====================================================

            _btnServiceWindow.Click +=
                BtnServiceWindow_Click;

            // IMPORTANT:
            // Huwag mag-add ng Load event dito kung
            // naka-connect na ito sa Designer.
        }

        // =========================================================
        // SERVICE SELECTION
        // =========================================================

        private void CmbService_SelectedIndexChanged(
            object? sender,
            EventArgs e)
        {
            if (_isLoading)
                return;

            try
            {
                // Refresh live queue
                _presenter.RefreshQueueView();

                // Refresh chart
                LoadQueueAnalytics();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    "[CashierView] Service selection error: " +
                    ex
                );

                ShowMessage(
                    $"Failed to refresh queue:\n\n{ex.Message}",
                    "Error",
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================================================
        // SERVE NEXT BUTTON
        // =========================================================

        private void BtnServeNext_Click(
            object? sender,
            EventArgs e)
        {
            try
            {
                // =================================================
                // SERVE CUSTOMER
                // =================================================

                _presenter.ServeNext();

                // =================================================
                // REFRESH QUEUE
                // =================================================

                _presenter.RefreshQueueView();

                // =================================================
                // REFRESH CHART
                // =================================================

                LoadQueueAnalytics();

                // =================================================
                // FORCE UI REFRESH
                // =================================================

                _dgvQueue.Refresh();
                formsPlot1.Refresh();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    "[CashierView] Serve failed: " +
                    ex
                );

                ShowMessage(
                    $"Serve failed: {ex.Message}",
                    "Error",
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================================================
        // REFRESH BUTTON
        // =========================================================

        private void BtnRefresh_Click(
            object? sender,
            EventArgs e)
        {
            RefreshCashierData();
        }

        // =========================================================
        // REFRESH EVERYTHING
        // =========================================================

        private void RefreshCashierData()
        {
            try
            {
                Debug.WriteLine(
                    "[CashierView] Refreshing cashier data..."
                );

                // =================================================
                // REFRESH LIVE QUEUE
                // =================================================

                _presenter.RefreshQueueView();

                // =================================================
                // REFRESH CHART
                // =================================================

                LoadQueueAnalytics();

                // =================================================
                // FORCE UI REFRESH
                // =================================================

                _dgvQueue.Refresh();
                formsPlot1.Refresh();

                Debug.WriteLine(
                    "[CashierView] Refresh completed."
                );
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    "[CashierView] Refresh failed: " +
                    ex
                );

                ShowMessage(
                    $"Refresh failed: {ex.Message}",
                    "Refresh Error",
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================================================
        // SERVICE WINDOW
        // =========================================================

        private void BtnServiceWindow_Click(
            object? sender,
            EventArgs e)
        {
            try
            {
                var svc = new CashierWindows();

                // =================================================
                // DISPLAY CURRENT QUEUE
                // =================================================

                svc.DisplayFromDataGrid(_dgvQueue);

                // =================================================
                // UPDATE CASHIER WINDOWS WHEN GRID CHANGES
                // =================================================

                DataGridViewBindingCompleteEventHandler handler = null!;

                handler = (sender2, args) =>
                {
                    try
                    {
                        if (!svc.IsDisposed)
                        {
                            svc.DisplayFromDataGrid(
                                _dgvQueue
                            );
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine(
                            "[CashierView] " +
                            "CashierWindows update failed: " +
                            ex.Message
                        );
                    }
                };

                _dgvQueue.DataBindingComplete += handler;

                // =================================================
                // REMOVE EVENT WHEN WINDOW CLOSES
                // =================================================

                svc.FormClosed += (o, args) =>
                {
                    _dgvQueue.DataBindingComplete -= handler;
                };

                svc.Show(this);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    "[CashierView] Service window failed: " +
                    ex
                );

                ShowMessage(
                    $"Failed to open service window: {ex.Message}",
                    "Error",
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================================================
        // CURRENT QUEUE
        // =========================================================

        public BindingList<QueueEntry>? CurrentQueue
        {
            get;
            private set;
        }

        // =========================================================
        // QUEUE CHANGED EVENT
        // =========================================================

        public event EventHandler? QueueChanged;

        // =========================================================
        // BIND QUEUE
        // =========================================================

        public void BindQueue(
            BindingList<QueueEntry> view)
        {
            if (InvokeRequired)
            {
                Invoke(
                    new Action(
                        () => BindQueue(view)
                    )
                );

                return;
            }

            try
            {
                // =================================================
                // CREATE BINDING SOURCE ONCE
                // =================================================

                if (_bindingSource == null)
                {
                    _bindingSource =
                        new BindingSource();

                    _dgvQueue.DataSource =
                        _bindingSource;
                }

                // =================================================
                // BIND DATA
                // =================================================

                _bindingSource.DataSource =
                    view;

                CurrentQueue =
                    view;

                // =================================================
                // NOTIFY OTHER COMPONENTS
                // =================================================

                QueueChanged?.Invoke(
                    this,
                    EventArgs.Empty
                );

                // =================================================
                // ENABLE / DISABLE SERVE NEXT
                // =================================================

                _btnServeNext.Enabled =
                    view != null &&
                    view.Count > 0;

                Debug.WriteLine(
                    "[CashierView] BindQueue: " +
                    $"Count={view?.Count ?? 0}"
                );
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    "[CashierView] BindQueue failed: " +
                    ex
                );

                ShowMessage(
                    $"Failed to display queue: {ex.Message}",
                    "Queue Error",
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================================================
        // SELECTED SERVICE
        // =========================================================

        public string SelectedService
        {
            get
            {
                if (InvokeRequired)
                {
                    return (string)Invoke(
                        new Func<string>(
                            () => SelectedService
                        )
                    );
                }

                return
                    _cmbService.SelectedItem?.ToString()
                    ?? "All";
            }
        }

        // =========================================================
        // DISPLAY SERVED TICKET
        // =========================================================

        public void DisplayServedTicket(
            QueueEntry entry)
        {
            if (entry == null)
                return;

            ShowMessage(
                $"Now serving {entry.TicketLabel}\n\n" +
                $"Service: {entry.Service}\n" +
                $"Purpose: {entry.Purpose}",
                "Serving Next",
                MessageBoxIcon.Information
            );
        }

        // =========================================================
        // SHOW MESSAGE
        // =========================================================

        public void ShowMessage(
            string text,
            string caption,
            MessageBoxIcon icon)
        {
            if (InvokeRequired)
            {
                Invoke(
                    new Action(
                        () =>
                            ShowMessage(
                                text,
                                caption,
                                icon
                            )
                    )
                );

                return;
            }

            MessageBox.Show(
                this,
                text,
                caption,
                MessageBoxButtons.OK,
                icon
            );
        }

        // =========================================================
        // SET SELECTED SERVICE
        // =========================================================

        public void SetSelectedService(
            string service)
        {
            if (InvokeRequired)
            {
                Invoke(
                    new Action(
                        () =>
                            SetSelectedService(service)
                    )
                );

                return;
            }

            if (string.IsNullOrWhiteSpace(service))
                return;

            int index =
                _cmbService.FindStringExact(
                    service
                );

            if (index >= 0)
            {
                _cmbService.SelectedIndex =
                    index;
            }
            else
            {
                _cmbService.Text =
                    service;
            }
        }

        // =========================================================
        // REFRESH QUEUE VIEW
        // =========================================================

        public void RefreshQueueView()
        {
            if (InvokeRequired)
            {
                Invoke(
                    new Action(
                        () => RefreshQueueView()
                    )
                );

                return;
            }

            try
            {
                _presenter.RefreshQueueView();

                // Refresh chart
                LoadQueueAnalytics();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    "[CashierView] RefreshQueueView failed: " +
                    ex
                );

                ShowMessage(
                    $"Failed to refresh queue: {ex.Message}",
                    "Refresh Error",
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================================================
        // CUSTOMERS SERVED CHART
        // =========================================================

        private void LoadQueueAnalytics()
        {
            try
            {
                // =================================================
                // CHECK CHART
                // =================================================

                if (formsPlot1 == null ||
                    formsPlot1.IsDisposed)
                {
                    return;
                }

                // =================================================
                // DEFAULT COUNTS
                // =================================================

                int window1 = 0;
                int window2 = 0;
                int window3 = 0;
                int window4 = 0;

                // =================================================
                // DATABASE CONNECTION
                // =================================================

                using SqlConnection connection =
                    new SqlConnection(
                        DbConfig.ConnectionString
                    );

                connection.Open();

                // =================================================
                // GET SERVED HISTORY
                //
                // We use ServiceTicketNumber and TicketNumber
                // because older records may only have:
                //
                // Service = "Cashier"
                //
                // while newer records may have:
                //
                // Service = "Cashier - Window 1"
                // Service = "Cashier - Window 2"
                // etc.
                // =================================================

                string query = @"
                    SELECT
                        Service,
                        TicketNumber,
                        ServiceTicketNumber
                    FROM dbo.QueueHistory
                    ORDER BY ServedAt ASC;
                ";

                using SqlCommand command =
                    new SqlCommand(
                        query,
                        connection
                    );

                using SqlDataReader reader =
                    command.ExecuteReader();

                // =================================================
                // READ HISTORY
                // =================================================

                while (reader.Read())
                {
                    string service =
                        reader["Service"]?.ToString()
                        ?? "";

                    int ticketNumber = 0;

                    int serviceTicketNumber = 0;

                    // =================================================
                    // TICKET NUMBER
                    // =================================================

                    if (
                        reader["TicketNumber"] !=
                        DBNull.Value
                    )
                    {
                        int.TryParse(
                            reader["TicketNumber"]
                                .ToString(),
                            out ticketNumber
                        );
                    }

                    // =================================================
                    // SERVICE TICKET NUMBER
                    // =================================================

                    if (
                        reader["ServiceTicketNumber"] !=
                        DBNull.Value
                    )
                    {
                        int.TryParse(
                            reader["ServiceTicketNumber"]
                                .ToString(),
                            out serviceTicketNumber
                        );
                    }

                    // =================================================
                    // DETERMINE WINDOW
                    // =================================================

                    int window =
                        GetHistoryWindow(
                            service,
                            ticketNumber,
                            serviceTicketNumber
                        );

                    // =================================================
                    // ADD COUNT
                    // =================================================

                    switch (window)
                    {
                        case 1:
                            window1++;
                            break;

                        case 2:
                            window2++;
                            break;

                        case 3:
                            window3++;
                            break;

                        case 4:
                            window4++;
                            break;
                    }
                }

                // =================================================
                // DEBUG
                // =================================================

                Debug.WriteLine(
                    "======================================"
                );

                Debug.WriteLine(
                    "[CashierView] CUSTOMERS SERVED"
                );

                Debug.WriteLine(
                    $"Window 1 = {window1}"
                );

                Debug.WriteLine(
                    $"Window 2 = {window2}"
                );

                Debug.WriteLine(
                    $"Window 3 = {window3}"
                );

                Debug.WriteLine(
                    $"Window 4 = {window4}"
                );

                Debug.WriteLine(
                    "======================================"
                );

                // =================================================
                // CLEAR OLD CHART
                // =================================================

                formsPlot1.Plot.Clear();

                // =================================================
                // VALUES
                // =================================================

                double[] values =
                {
                    window1,
                    window2,
                    window3,
                    window4
                };

                // =================================================
                // CREATE BAR CHART
                // =================================================

                var bars =
                    formsPlot1.Plot.Add.Bars(
                        values
                    );

                // =================================================
                // SET BAR POSITIONS
                // =================================================

                for (
                    int i = 0;
                    i < bars.Bars.Count;
                    i++
                )
                {
                    bars.Bars[i].Position =
                        i;

                    bars.Bars[i].Size =
                        0.60;
                }

                // =================================================
                // X AXIS LIMIT
                // =================================================

                formsPlot1.Plot.Axes.SetLimitsX(
                    -0.5,
                    3.5
                );

                // =================================================
                // Y AXIS
                //
                // 0
                // 5
                // 10
                // 15
                // 20
                // 25
                // =================================================

                formsPlot1.Plot.Axes.SetLimitsY(
                    0,
                    25
                );

                // =================================================
                // Y AXIS INTERVAL
                // =================================================

                formsPlot1.Plot.Axes.Left.TickGenerator =
                    new ScottPlot.TickGenerators.NumericFixedInterval(
                        5
                    );

                // =================================================
                // X AXIS LABELS
                // =================================================

                formsPlot1.Plot.Axes.Bottom.TickGenerator =
                    new ScottPlot.TickGenerators.NumericManual(
                        new double[]
                        {
                            0,
                            1,
                            2,
                            3
                        },
                        new string[]
                        {
                            "W1",
                            "W2",
                            "W3",
                            "W4"
                        }
                    );

                // =================================================
                // TITLE
                // =================================================

                formsPlot1.Plot.Title(
                    "Customers Served"
                );

                // =================================================
                // X LABEL
                // =================================================

                formsPlot1.Plot.XLabel(
                    "Service Window"
                );

                // =================================================
                // Y LABEL
                // =================================================

                formsPlot1.Plot.YLabel(
                    "Customers"
                );

                // =================================================
                // REFRESH CHART
                // =================================================

                formsPlot1.Refresh();

                Debug.WriteLine(
                    "[CashierView] Chart refreshed successfully."
                );
            }
            catch (Exception ex)
            {
                // =================================================
                // NO POPUP
                //
                // Para hindi maistorbo ang cashier.
                // Check Output > Debug kung may database error.
                // =================================================

                Debug.WriteLine(
                    "======================================"
                );

                Debug.WriteLine(
                    "[CashierView] CHART ERROR"
                );

                Debug.WriteLine(
                    ex.ToString()
                );

                Debug.WriteLine(
                    "======================================"
                );
            }
        }

        // =========================================================
        // GET WINDOW NUMBER FROM HISTORY
        // =========================================================

        private static int GetHistoryWindow(
            string service,
            int ticketNumber,
            int serviceTicketNumber)
        {
            if (string.IsNullOrWhiteSpace(service))
            {
                service = "";
            }

            string normalized =
                service
                    .Trim()
                    .ToLowerInvariant();

            // =====================================================
            // EXPLICIT:
            //
            // Cashier - Window 1
            // Cashier - Window 2
            // Cashier - Window 3
            // Cashier - Window 4
            // =====================================================

            Match match =
                Regex.Match(
                    normalized,
                    @"window\s*([1-4])",
                    RegexOptions.IgnoreCase
                );

            if (match.Success)
            {
                if (
                    int.TryParse(
                        match.Groups[1].Value,
                        out int explicitWindow
                    )
                )
                {
                    return explicitWindow;
                }
            }

            // =====================================================
            // W1 / W2 / W3 / W4
            // =====================================================

            match =
                Regex.Match(
                    normalized,
                    @"\bw\s*([1-4])\b",
                    RegexOptions.IgnoreCase
                );

            if (match.Success)
            {
                if (
                    int.TryParse(
                        match.Groups[1].Value,
                        out int w
                    )
                )
                {
                    return w;
                }
            }

            // =====================================================
            // GENERIC CASHIER
            //
            // Example:
            //
            // Service = Cashier
            //
            // ServiceTicketNumber:
            //
            // 1  -> W1
            // 2  -> W2
            // 3  -> W3
            // 4  -> W4
            // 5  -> W1
            // 6  -> W2
            // 7  -> W3
            // 8  -> W4
            //
            // =====================================================

            if (
                normalized.Contains("cashier") ||
                normalized == "cashier"
            )
            {
                int sequence =
                    serviceTicketNumber > 0
                        ? serviceTicketNumber
                        : ticketNumber;

                if (sequence <= 0)
                {
                    sequence = 1;
                }

                return
                    ((sequence - 1) % 4) + 1;
            }

            // =====================================================
            // UNKNOWN
            // =====================================================

            return 0;
        }

        // =========================================================
        // FORM LOAD
        // =========================================================

        private void CashierView_Load(
            object? sender,
            EventArgs e)
        {
            try
            {
                _isLoading = true;

                Debug.WriteLine(
                    "[CashierView] Loading..."
                );

                // =================================================
                // DEFAULT SERVICE
                // =================================================

                if (_cmbService.Items.Count > 0)
                {
                    _cmbService.SelectedIndex = 0;
                }

                // =================================================
                // LOAD LIVE QUEUE
                // =================================================

                _presenter.RefreshQueueView();

                // =================================================
                // LOAD CHART
                // =================================================

                LoadQueueAnalytics();

                Debug.WriteLine(
                    "[CashierView] Loaded successfully."
                );
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    "[CashierView] Initial load failed: " +
                    ex
                );

                ShowMessage(
                    $"Failed to load queue: {ex.Message}",
                    "Cashier Error",
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                _isLoading = false;
            }
        }
    }
}