using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;
using System.Collections.Generic;
using CampusQ.MVP.Models;
using CampusQ.MVP.Presenters;
using CampusQ.MVP.Data;
using CampusQ;

namespace CampusQ.MVP.Views
{
    public partial class AdmissionView : Form, IAdmissionView
    {
        private readonly AdmissionPresenter _presenter;
        private readonly QueueRepository _analyticsRepo;

        private BindingSource? _bindingSource;

        public AdmissionView()
        {
            InitializeComponent();

            // Prepare database/repository for analytics.
            DbConfig.EnsureDatabaseAndTables();

            _analyticsRepo =
                new QueueRepository(
                    DbConfig.ConnectionString);

            // Create presenter after UI is initialized.
            _presenter =
                new AdmissionPresenter(this);

            // Service selection
            _cmbService.SelectedIndexChanged +=
                (s, e) =>
                {
                    _presenter.RefreshQueueView();
                    LoadQueueAnalytics();
                };

            // Serve Next
            _btnServeNext.Click +=
                (s, e) =>
                {
                    try
                    {
                        _presenter.ServeNext();

                        // Refresh today's analytics
                        LoadQueueAnalytics();
                    }
                    catch (Exception ex)
                    {
                        ShowMessage(
                            $"Serve failed: {ex.Message}",
                            "Error",
                            MessageBoxIcon.Error);
                    }
                };

            // Refresh Queue
            _btnRefresh.Click +=
                (s, e) =>
                {
                    try
                    {
                        _presenter.RefreshQueueView();

                        // Refresh today's analytics
                        LoadQueueAnalytics();
                    }
                    catch (Exception ex)
                    {
                        ShowMessage(
                            $"Refresh failed: {ex.Message}",
                            "Error",
                            MessageBoxIcon.Error);
                    }
                };

            // Open Admission Windows
            _btnServiceWindow.Click +=
                (s, e) =>
                {
                    try
                    {
                        var svc =
                            new AdmissionWindows();

                        // Immediately populate labels
                        // from current grid.
                        svc.DisplayFromDataGrid(
                            _dgvQueue);

                        DataGridViewBindingCompleteEventHandler
                            handler = null!;

                        handler =
                            (sender, args) =>
                            {
                                try
                                {
                                    svc.DisplayFromDataGrid(
                                        _dgvQueue);
                                }
                                catch
                                {
                                    // Ignore display refresh errors.
                                }
                            };

                        _dgvQueue.DataBindingComplete +=
                            handler;

                        svc.FormClosed +=
                            (o, args) =>
                            {
                                _dgvQueue.DataBindingComplete -=
                                    handler;
                            };

                        svc.Show();
                    }
                    catch (Exception ex)
                    {
                        ShowMessage(
                            $"Failed to open service window: {ex.Message}",
                            "Error",
                            MessageBoxIcon.Error);
                    }
                };

            // Initial analytics load
            LoadQueueAnalytics();
        }

        // ============================================================
        // DAILY QUEUE ANALYTICS
        // ============================================================
        private void LoadQueueAnalytics()
        {
            try
            {
                if (_formsPlotAnalytics == null)
                    return;

                Dictionary<int, int> counts =
                    _analyticsRepo
                        .GetTodayAdmissionServedByWindow();

                int window1 =
                    counts.TryGetValue(1, out var w1)
                        ? w1
                        : 0;

                int window2 =
                    counts.TryGetValue(2, out var w2)
                        ? w2
                        : 0;

                double[] values =
                {
                    window1,
                    window2
                };

                _formsPlotAnalytics.Plot.Clear();

                // Add exactly two bars:
                // W1 and W2
                var bars =
                    _formsPlotAnalytics.Plot.Add.Bars(values);

                // Give each bar its own position.
                for (int i = 0; i < bars.Bars.Count; i++)
                {
                    bars.Bars[i].Position = i;
                }

                // X-axis labels
                _formsPlotAnalytics.Plot.Axes.Bottom.SetTicks(
                    new double[] { 0, 1 },
                    new string[] { "W1", "W2" });

                // Make sure zero is visible.
                double maxValue =
                    Math.Max(window1, window2);

                double upperLimit =
                    maxValue <= 0
                        ? 5
                        : Math.Max(5, maxValue + 2);

                _formsPlotAnalytics.Plot.Axes.SetLimits(
                    -0.5,
                    1.5,
                    0,
                    upperLimit);

                // Title
                _formsPlotAnalytics.Plot.Title(
                    "Customers Served");

                _formsPlotAnalytics.Plot.Axes.Left.Label.Text =
                    "Customers";

                _formsPlotAnalytics.Plot.Axes.Bottom.Label.Text =
                    "Window";

                _formsPlotAnalytics.Refresh();

                Debug.WriteLine(
                    $"[AdmissionView] Daily Analytics " +
                    $"W1={window1}, W2={window2}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    $"[AdmissionView] LoadQueueAnalytics failed: {ex}");

                try
                {
                    _formsPlotAnalytics?.Plot.Clear();

                    _formsPlotAnalytics?.Plot.Title(
                        "Customers Served");

                    _formsPlotAnalytics?.Refresh();
                }
                catch
                {
                    // Ignore chart cleanup errors.
                }
            }
        }

        // ============================================================
        // IAdmissionView IMPLEMENTATION
        // ============================================================

        public BindingList<QueueEntry>? CurrentQueue
        {
            get;
            private set;
        }

        public event EventHandler? QueueChanged;

        public void BindQueue(
            BindingList<QueueEntry> view)
        {
            if (InvokeRequired)
            {
                Invoke(
                    new Action(
                        () => BindQueue(view)));

                return;
            }

            try
            {
                if (_bindingSource == null)
                {
                    _bindingSource =
                        new BindingSource();

                    _dgvQueue.DataSource =
                        _bindingSource;
                }

                _bindingSource.DataSource =
                    view;

                CurrentQueue = view;

                QueueChanged?.Invoke(
                    this,
                    EventArgs.Empty);

                _btnServeNext.Enabled =
                    view != null &&
                    view.Count > 0;

                Debug.WriteLine(
                    $"[AdmissionView] BindQueue called. " +
                    $"ViewCount={view?.Count ?? 0}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    $"[AdmissionView] BindQueue failed: {ex}");
            }
        }

        public string SelectedService
        {
            get
            {
                return (
                    _cmbService
                        ?.SelectedItem
                        ?.ToString()
                    ?? "All").Trim();
            }
        }

        public void SetSelectedService(
            string service)
        {
            if (_cmbService == null)
                return;

            if (string.IsNullOrWhiteSpace(service))
                service = "All";

            _cmbService.SelectedItem =
                service;
        }

        public void RefreshQueueView()
        {
            _presenter.RefreshQueueView();

            LoadQueueAnalytics();
        }

        public void DisplayServedTicket(
            QueueEntry entry)
        {
            try
            {
                var label =
                    entry?.TicketLabel
                    ?? "Unknown";

                Debug.WriteLine(
                    $"[AdmissionView] " +
                    $"DisplayServedTicket: {label}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    $"[AdmissionView] " +
                    $"DisplayServedTicket failed: {ex}");
            }
        }

        public void ShowMessage(
            string text,
            string caption,
            MessageBoxIcon icon)
        {
            MessageBox.Show(
                this,
                text,
                caption,
                MessageBoxButtons.OK,
                icon);
        }
    }
}