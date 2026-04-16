using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ShopSmart.Services
{
    public class DataService
    {
        private static readonly string DataFolder   = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
        private static readonly string BackupFolder = Path.Combine(DataFolder, "backup");
        private static readonly string LogFile      = Path.Combine(DataFolder, "activity.log");
        private const           long   MaxLogBytes  = 5 * 1024 * 1024; // 5 MB

        private static readonly JsonSerializerOptions _opts = new()
        {
            WriteIndented       = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Converters          = { new JsonStringEnumConverter() }
        };

        // Ensure data directories exist
        public DataService()
        {
            Directory.CreateDirectory(DataFolder);
            Directory.CreateDirectory(BackupFolder);
        }

        // ── Generic Save ───────────────────────────────────────────────
        public async Task SaveAsync<T>(string fileName, T data)
        {
            try
            {
                Directory.CreateDirectory(DataFolder);
                string path = Path.Combine(DataFolder, fileName);
                string json = JsonSerializer.Serialize(data, _opts);
                await File.WriteAllTextAsync(path, json, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                await LogActivityAsync("ERROR", $"SaveAsync failed for {fileName}: {ex.Message}");
            }
        }

        // ── Generic Load ───────────────────────────────────────────────
        public async Task<T> LoadAsync<T>(string fileName) where T : new()
        {
            try
            {
                string path = Path.Combine(DataFolder, fileName);
                if (!File.Exists(path)) return new T();
                string json = await File.ReadAllTextAsync(path, Encoding.UTF8);
                return JsonSerializer.Deserialize<T>(json, _opts) ?? new T();
            }
            catch (JsonException ex)
            {
                await LogActivityAsync("ERROR", $"JSON corrupt in {fileName}: {ex.Message} — attempting backup restore");
                return await RestoreFromBackupAsync<T>(fileName);
            }
            catch (Exception ex)
            {
                await LogActivityAsync("ERROR", $"LoadAsync failed for {fileName}: {ex.Message}");
                return new T();
            }
        }

        // ── Backup ─────────────────────────────────────────────────────
        public async Task BackupAsync(string fileName)
        {
            try
            {
                string source = Path.Combine(DataFolder, fileName);
                if (!File.Exists(source)) return;

                Directory.CreateDirectory(BackupFolder);
                string stamp  = DateTime.Now.ToString("yyyyMMdd_HHmm");
                string prefix = Path.GetFileNameWithoutExtension(fileName);
                string ext    = Path.GetExtension(fileName);
                string dest   = Path.Combine(BackupFolder, $"{prefix}_{stamp}{ext}");
                await File.WriteAllTextAsync(dest, await File.ReadAllTextAsync(source));
            }
            catch (Exception ex)
            {
                await LogActivityAsync("ERROR", $"BackupAsync failed for {fileName}: {ex.Message}");
            }
        }

        // ── Prune old backups — keep only last N ───────────────────────
        public void PruneBackups(string filePrefix, int keepCount = 7)
        {
            try
            {
                var files = Directory.GetFiles(BackupFolder, $"{filePrefix}_*")
                                     .OrderByDescending(f => f)
                                     .ToList();
                foreach (var old in files.Skip(keepCount))
                    File.Delete(old);
            }
            catch (Exception ex)
            {
                _ = LogActivityAsync("ERROR", $"PruneBackups failed: {ex.Message}");
            }
        }

        // ── Activity Log ───────────────────────────────────────────────
        private static readonly object _logLock = new();

        public async Task LogActivityAsync(string action, string details)
        {
            try
            {
                Directory.CreateDirectory(DataFolder);
                RotateLogIfNeeded();
                string line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {action} {details}{Environment.NewLine}";
                lock (_logLock)
                {
                    File.AppendAllText(LogFile, line, Encoding.UTF8);
                }
            }
            catch
            {
                // Never crash for a log error
            }
            await Task.CompletedTask;
        }

        public string[] ReadLastLogLines(int count = 20)
        {
            try
            {
                if (!File.Exists(LogFile)) return Array.Empty<string>();
                var lines = File.ReadAllLines(LogFile, Encoding.UTF8);
                return lines.TakeLast(count).ToArray();
            }
            catch { return Array.Empty<string>(); }
        }

        // ── Private Helpers ────────────────────────────────────────────
        private static void RotateLogIfNeeded()
        {
            try
            {
                if (!File.Exists(LogFile)) return;
                var info = new FileInfo(LogFile);
                if (info.Length < MaxLogBytes) return;

                string stamp   = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string rotated = Path.Combine(DataFolder, $"activity_{stamp}.log");
                File.Move(LogFile, rotated);
            }
            catch { }
        }

        private async Task<T> RestoreFromBackupAsync<T>(string fileName) where T : new()
        {
            try
            {
                string prefix  = Path.GetFileNameWithoutExtension(fileName);
                string ext     = Path.GetExtension(fileName);
                var backups    = Directory.GetFiles(BackupFolder, $"{prefix}_*{ext}")
                                          .OrderByDescending(f => f)
                                          .ToList();
                if (!backups.Any()) return new T();

                string json = await File.ReadAllTextAsync(backups.First());
                return JsonSerializer.Deserialize<T>(json, _opts) ?? new T();
            }
            catch
            {
                return new T();
            }
        }
    }
}
