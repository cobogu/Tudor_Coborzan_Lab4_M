using System;
using System.Collections.Generic;

namespace ProiectBigData.Models
{
    public class DashboardViewModel
    {
        public int TotalPredictions { get; set; }
        public List<PaymentTypeStat> PaymentTypeStats { get; set; } = new();
        public List<PriceBucketStat> PriceBuckets { get; set; } = new();

        // --- Adăugăm proprietățile pentru filtrare ---
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}