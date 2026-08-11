using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

using CampusQ.MVP.Models;
using CampusQ.MVP.Views;
using CampusQ.MVP.Data;

namespace CampusQ.MVP.Presenters
{
    public class StaffPresenter
    {
        private readonly IStaffView _view;

        private readonly List<QueueEntry> _masterQueue = new();

        private static int _nextTicketNumber = 1;

        private readonly QueueRepository _queueRepo;

        // =========================================================
        // CONSTRUCTOR
        // =========================================================

        public StaffPresenter(IStaffView view)
        {
            _view = view;

            // Make sure database and tables exist
            DbConfig.EnsureDatabaseAndTables();

            _queueRepo =
                new QueueRepository(
                    DbConfig.ConnectionString);

            // Load active queue
            LoadQueue();

            // Apply current service filter
            ApplyFilter();
        }

        // =========================================================
        // ADD TO QUEUE
        // =========================================================

        public void AddToQueue(
            string purpose,
            string service)
        {
            // If caller did not provide service,
            // use selected service from Staff form.
            var effectiveService =
                !string.IsNullOrWhiteSpace(service)
                    ? service
                    : (_view.SelectedService ?? "");

            var entry = new QueueEntry
            {
                Purpose =
                    string.IsNullOrWhiteSpace(purpose)
                        ? "Unknown"
                        : purpose,

                Service =
                    NormalizeService(effectiveService),

                TimeAdded =
                    DateTime.Now
            };

            // Save to SQL Server
            _queueRepo.Add(entry);

            // Add to current memory queue
            _masterQueue.Add(entry);

            // Refresh display
            ApplyFilter();
        }

        // =========================================================
        // CHECK RC / CREDENTIAL REQUEST
        // =========================================================

        private static bool IsRCRequest(
            QueueEntry? entry)
        {
            if (entry == null)
                return false;

            // Check ticket label
            var label = entry.TicketLabel;

            if (!string.IsNullOrWhiteSpace(label) &&
                label.StartsWith(
                    "RC",
                    StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            // Check purpose
            var purpose =
                entry.Purpose ?? string.Empty;

            if (purpose.IndexOf(
                    "credential",
                    StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return true;
            }

            // Treat "rc" as a standalone token
            var p =
                purpose.ToLowerInvariant();

            var separators =
                new[]
                {
                    ' ',
                    '\t',
                    '/',
                    '\\',
                    ',',
                    ';',
                    '-',
                    '_',
                    '.',
                    '(',
                    ')',
                    '[',
                    ']'
                };

            var tokens =
                p.Split(
                    separators,
                    StringSplitOptions.RemoveEmptyEntries);

            if (tokens.Any(t => t == "rc"))
                return true;

            return false;
        }

        // =========================================================
        // NORMALIZE SERVICE
        // =========================================================

        private static string NormalizeService(
            string? service)
        {
            if (string.IsNullOrWhiteSpace(service))
                return "Other";

            var s =
                service.Trim();

            var lower =
                s.ToLowerInvariant();

            // Cashier
            if (lower.Contains("cash") ||
                lower.Contains("window") ||
                Regex.IsMatch(
                    lower,
                    @"(^|\s)w\s*\d",
                    RegexOptions.IgnoreCase))
            {
                return "Cashier";
            }

            // Registrar
            if (lower.Contains("registr") ||
                lower.Equals(
                    "reg",
                    StringComparison.OrdinalIgnoreCase) ||
                lower.StartsWith("reg ") ||
                lower.Contains(" reg"))
            {
                return "Registrar";
            }

            // Admission
            if (lower.Contains("admission") ||
                lower.Equals(
                    "adm",
                    StringComparison.OrdinalIgnoreCase))
            {
                return "Admission";
            }

            if (string.Equals(
                    s,
                    "Registrar",
                    StringComparison.OrdinalIgnoreCase) ||

                string.Equals(
                    s,
                    "Other",
                    StringComparison.OrdinalIgnoreCase) ||

                string.Equals(
                    s,
                    "Cashier",
                    StringComparison.OrdinalIgnoreCase) ||

                string.Equals(
                    s,
                    "Admission",
                    StringComparison.OrdinalIgnoreCase))
            {
                return CultureInfo.CurrentCulture
                    .TextInfo
                    .ToTitleCase(
                        s.ToLowerInvariant());
            }

            return "Other";
        }

        // =========================================================
        // APPLY FILTER
        // =========================================================

        private void ApplyFilter()
        {
            // Only Registrar queue
            var reg =
                _masterQueue
                    .Where(q =>
                        string.Equals(
                            q.Service,
                            "Registrar",
                            StringComparison.OrdinalIgnoreCase))
                    .OrderBy(q => q.TicketNumber)
                    .ToList();

            IEnumerable<QueueEntry> filtered =
                reg;

            var selected =
                (_view.SelectedService ?? string.Empty)
                .Trim();

            // =====================================================
            // REGISTRAR WINDOWS
            // =====================================================

            if (selected.StartsWith(
                    "Registrar",
                    StringComparison.OrdinalIgnoreCase) &&
                reg.Any())
            {
                int? window = null;

                // W1
                if (selected.IndexOf(
                        "W1",
                        StringComparison.OrdinalIgnoreCase) >= 0 ||
                    selected.IndexOf(
                        "W 1",
                        StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    window = 1;
                }

                // W2
                else if (selected.IndexOf(
                             "W2",
                             StringComparison.OrdinalIgnoreCase) >= 0 ||
                         selected.IndexOf(
                             "W 2",
                             StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    window = 2;
                }

                if (window.HasValue)
                {
                    // =================================================
                    // WINDOW 1
                    // Normal registrar requests
                    // =================================================

                    if (window == 1)
                    {
                        filtered =
                            reg
                                .Where(q =>
                                    !IsRCRequest(q))
                                .OrderBy(q =>
                                    q.TicketNumber);
                    }

                    // =================================================
                    // WINDOW 2
                    // Credential / RC requests
                    // =================================================

                    else if (window == 2)
                    {
                        filtered =
                            reg
                                .Where(q =>
                                    IsRCRequest(q))
                                .OrderBy(q =>
                                    q.TicketNumber);
                    }
                }
            }

            var view =
                new BindingList<QueueEntry>(
                    filtered.ToList());

            _view.BindQueue(view);
        }

        // =========================================================
        // SERVE NEXT
        // =========================================================

        public void ServeNext()
        {
            string selected =
                _view.SelectedService ??
                "Registrar - W1";

            QueueEntry? next = null;

            // Get active Registrar queue
            var reg =
                _masterQueue
                    .Where(q =>
                        string.Equals(
                            q.Service,
                            "Registrar",
                            StringComparison.OrdinalIgnoreCase))
                    .OrderBy(q =>
                        q.TicketNumber)
                    .ToList();

            if (!reg.Any())
            {
                next = null;
            }
            else
            {
                int? window = null;

                // W1
                if (selected.IndexOf(
                        "W1",
                        StringComparison.OrdinalIgnoreCase) >= 0 ||
                    selected.IndexOf(
                        "W 1",
                        StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    window = 1;
                }

                // W2
                else if (selected.IndexOf(
                             "W2",
                             StringComparison.OrdinalIgnoreCase) >= 0 ||
                         selected.IndexOf(
                             "W 2",
                             StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    window = 2;
                }

                // =================================================
                // WINDOW 1
                // =================================================

                if (window == 1)
                {
                    next =
                        reg.FirstOrDefault(
                            q => !IsRCRequest(q));
                }

                // =================================================
                // WINDOW 2
                // =================================================

                else if (window == 2)
                {
                    next =
                        reg.FirstOrDefault(
                            q => IsRCRequest(q));
                }

                // =================================================
                // DEFAULT
                // =================================================

                else
                {
                    next =
                        reg.FirstOrDefault();
                }
            }

            // =====================================================
            // NO QUEUE
            // =====================================================

            if (next == null)
            {
                _view.ShowMessage(
                    "No one is currently in the registrar queue for the selected window.",
                    "Queue Empty",
                    MessageBoxIcon.Information);

                return;
            }

            // =====================================================
            // IMPORTANT
            // =====================================================
            //
            // Remove() does two things:
            //
            // 1. Copies the queue entry to QueueHistory
            // 2. Deletes it from active Queue
            //
            // This is where our analytics data is created.
            //

            _queueRepo.Remove(
                next.TicketNumber);

            // Remove from memory
            _masterQueue.Remove(next);

            // Refresh queue display
            ApplyFilter();

            // =====================================================
            // SHOW SERVING MESSAGE
            // =====================================================

            _view.ShowMessage(
                $"Now serving Ticket #{next.ServiceTicketNumber}\n" +
                $"Service: {next.Service}\n" +
                $"Purpose: {next.Purpose}",
                "Serving Next",
                MessageBoxIcon.Information);
        }

        // =========================================================
        // GET NEXT TICKET
        // =========================================================

        private static int GetNextTicket()
        {
            return
                System.Threading.Interlocked
                    .Increment(
                        ref _nextTicketNumber) - 1;
        }

        // =========================================================
        // LOAD ACTIVE QUEUE
        // =========================================================

        private void LoadQueue()
        {
            try
            {
                var list =
                    _queueRepo.GetAll();

                _masterQueue.Clear();

                if (list != null)
                {
                    _masterQueue.AddRange(list);
                }

                // Continue ticket numbering
                // based on active queue.
                _nextTicketNumber =
                    _masterQueue.Any()
                        ? _masterQueue.Max(
                            q => q.TicketNumber) + 1
                        : 1;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Failed to load queue: {ex}");
            }
        }

        // =========================================================
        // REFRESH QUEUE
        // =========================================================

        public void RefreshQueueView()
        {
            LoadQueue();

            ApplyFilter();
        }

        // =========================================================
        // =========================================================
        // QUEUE ANALYTICS
        // =========================================================
        // =========================================================

        /// <summary>
        /// Gets the number of served queue entries
        /// for the current month.
        ///
        /// W1 = Days 1 - 7
        /// W2 = Days 8 - 14
        /// W3 = Days 15 - 21
        /// W4 = Days 22 - End of Month
        ///
        /// DATA SOURCE:
        /// dbo.QueueHistory
        /// </summary>
        public int[] GetWeeklyQueueAnalytics()
        {
            int w1 = 0;
            int w2 = 0;
            int w3 = 0;
            int w4 = 0;

            try
            {
                // Get served queue history
                var history =
                    _queueRepo.GetHistoryAll();

                DateTime today =
                    DateTime.Today;

                // =================================================
                // LOOP THROUGH HISTORY
                // =================================================

                foreach (var entry in history)
                {
                    DateTime date;

                    // Use ServedAt as the analytics date
                    // because this represents when the queue
                    // was actually served.
                    if (entry.ServedAt.HasValue)
                    {
                        date =
                            entry.ServedAt.Value;
                    }
                    else
                    {
                        date =
                            entry.TimeAdded;
                    }

                    // Ignore invalid dates
                    if (date == DateTime.MinValue)
                        continue;

                    // =================================================
                    // CURRENT MONTH ONLY
                    // =================================================

                    if (date.Year != today.Year ||
                        date.Month != today.Month)
                    {
                        continue;
                    }

                    int day =
                        date.Day;

                    // =================================================
                    // WEEK 1
                    // 1 - 7
                    // =================================================

                    if (day >= 1 &&
                        day <= 7)
                    {
                        w1++;
                    }

                    // =================================================
                    // WEEK 2
                    // 8 - 14
                    // =================================================

                    else if (day >= 8 &&
                             day <= 14)
                    {
                        w2++;
                    }

                    // =================================================
                    // WEEK 3
                    // 15 - 21
                    // =================================================

                    else if (day >= 15 &&
                             day <= 21)
                    {
                        w3++;
                    }

                    // =================================================
                    // WEEK 4
                    // 22 - END OF MONTH
                    // =================================================

                    else
                    {
                        w4++;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Queue analytics error: {ex}");

                // Return zeros instead of crashing
                return new[]
                {
                    0,
                    0,
                    0,
                    0
                };
            }

            return new[]
            {
                w1,
                w2,
                w3,
                w4
            };
        }

        // =========================================================
        // GET TOTAL SERVED THIS MONTH
        // =========================================================

        public int GetMonthlyServedCount()
        {
            try
            {
                var history =
                    _queueRepo.GetHistoryAll();

                DateTime today =
                    DateTime.Today;

                return history.Count(entry =>
                {
                    DateTime date;

                    if (entry.ServedAt.HasValue)
                    {
                        date =
                            entry.ServedAt.Value;
                    }
                    else
                    {
                        date =
                            entry.TimeAdded;
                    }

                    if (date == DateTime.MinValue)
                        return false;

                    return
                        date.Year == today.Year &&
                        date.Month == today.Month;
                });
            }
            catch
            {
                return 0;
            }
        }

        // =========================================================
        // GET TOTAL HISTORY
        // =========================================================

        public int GetTotalHistoryCount()
        {
            try
            {
                var history =
                    _queueRepo.GetHistoryAll();

                return history.Count;
            }
            catch
            {
                return 0;
            }
        }

        // =========================================================
        // SERVICE WINDOW
        // =========================================================

        public void ServiceWindow()
        {
            Form service =
                new ServiceWindow();

            service.Show();
        }
    }
}