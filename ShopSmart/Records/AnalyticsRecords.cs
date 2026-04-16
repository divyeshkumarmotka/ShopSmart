using ShopSmart.Helpers;

namespace ShopSmart.Models
{
    public record CategorySummary(
        ProductCategory Category,
        int             ProductCount,
        decimal         Revenue,
        decimal         AvgPrice,
        decimal         SharePct
    );

    public record CustomerSummary(
        int     CustomerId,
        string  Name,
        int     TotalOrders,
        decimal TotalSpent,
        string  Tier           
    );

    public record ProductRankEntry(
        int    Rank,
        int    ProductId,
        string Name,
        double Score,          
        int    Change          
    );
    public record WeeklySales(
        DateTime WeekStart,
        decimal  Revenue,
        int      OrderCount,
        decimal  ChangePercent 
    );
}
