using ShopSmart.Helpers;

namespace ShopSmart.Services
{
    /// <summary>Delegate signature for all notification handlers in the system.</summary>
    public delegate void NotificationHandler(string message, NotificationType type);

    /// <summary>
    /// Central notification hub. Raises the static OnNotify event so all
    /// registered subscribers (ConsoleNotifier, LogNotifier) receive messages.
    /// </summary>
    public static class NotificationService
    {
        public static event NotificationHandler? OnNotify;

        /// <summary>Fires a notification to all registered subscribers.</summary>
        public static void Notify(string message, NotificationType type = NotificationType.Info)
            => OnNotify?.Invoke(message, type);
    }

    // ─────────────────────────────────────────────────────────────────────────
    // Subscriber 1 – Console output with colour coding
    // ─────────────────────────────────────────────────────────────────────────

    /// <summary>Subscriber that writes colour-coded messages to the console.</summary>
    public static class ConsoleNotifier
    {
        public static void Subscribe()   => NotificationService.OnNotify += Handle;
        public static void Unsubscribe() => NotificationService.OnNotify -= Handle;

        private static void Handle(string message, NotificationType type)
        {
            Console.ForegroundColor = type switch
            {
                NotificationType.Success => ConsoleColor.Green,
                NotificationType.Error   => ConsoleColor.Red,
                NotificationType.Warning => ConsoleColor.Yellow,
                _                        => ConsoleColor.White,
            };
            Console.WriteLine($"[{type.ToString().ToUpper()}] {message}");
            Console.ResetColor();
        }
    }

    // ─────────────────────────────────────────────────────────────────────────
    // Subscriber 2 – In-memory log with timestamps
    // ─────────────────────────────────────────────────────────────────────────

    /// <summary>Subscriber that accumulates timestamped log entries in memory.</summary>
    public static class LogNotifier
    {
        private static readonly List<string> _log = new();

        public static void Subscribe()   => NotificationService.OnNotify += Handle;
        public static void Unsubscribe() => NotificationService.OnNotify -= Handle;

        private static void Handle(string message, NotificationType type)
            => _log.Add($"[{DateTime.Now:HH:mm:ss}] [{type}] {message}");

        /// <summary>Returns all stored log entries for the current session.</summary>
        public static IReadOnlyList<string> GetLog() => _log.AsReadOnly();

        public static void ClearLog() => _log.Clear();
    }
}
