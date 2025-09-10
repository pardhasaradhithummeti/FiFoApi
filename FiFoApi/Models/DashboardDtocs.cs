namespace FiFoApi.Models
{
   
        public class DashboardSummaryDto
        {
            public decimal TotalPnl { get; set; }
            public int TotalTransactions { get; set; }
            public int TotalProducts { get; set; }
            public int ProfitableProducts { get; set; }
            public Dictionary<string, decimal> PnlByProduct { get; set; } = new Dictionary<string, decimal>();
        }
    }

