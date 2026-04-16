namespace ShopSmart.Interfaces
{
    public interface IExportable
    {
        void   ExportToFile(string path);
        string GenerateReport();
        string GenerateSummary();
    }
}
