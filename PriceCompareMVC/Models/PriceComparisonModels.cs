using System.ComponentModel.DataAnnotations;

namespace PriceCompareMVC.Models
{
    public class SearchViewModel
    {
        [Required(ErrorMessage = "Please enter a product to search")]
        [Display(Name = "Product")]
        public string ProductQuery { get; set; } = "iPhone 15";

        [Required(ErrorMessage = "Please enter a country")]
        [Display(Name = "Country")]
        public string Country { get; set; } = "South Africa";

        public int ResultsToShow { get; set; } = 50;
    }

    public class PriceComparisonResult
    {
        public bool Success { get; set; }
        public string Query { get; set; } = string.Empty;
        public CountryInfo? Country { get; set; }
        public List<ProductResult> Results { get; set; } = new();
        public int TotalFound { get; set; }
        public string[]? SearchStrategies { get; set; }
        public DateTime Timestamp { get; set; }
    }

    public class CountryInfo
    {
        public string IsoCode { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Currency { get; set; } = string.Empty;
        public bool IsValid { get; set; }
    }

    //public class ProductResult
    //{
    //    public string ProductName { get; set; } = string.Empty;
    //    public decimal Price { get; set; }
    //    public string Currency { get; set; } = string.Empty;
    //    public string OriginalPriceText { get; set; } = string.Empty;
    //    public string Link { get; set; } = string.Empty;
    //    public string Website { get; set; } = string.Empty;
    //    public int MatchConfidence { get; set; }
    //    public string MatchReason { get; set; } = string.Empty;
    //}
    public class ProductResult
    {
        public string ProductName { get; set; }      // Matches "productName"
        public decimal Price { get; set; }           // Matches "price"
        public string Currency { get; set; }         // Matches "currency"
        public string OriginalPriceText { get; set; } // Matches "originalPriceText"
        public string Link { get; set; }             // Matches "link"
        public string Website { get; set; }          // Matches "website"
        public int MatchConfidence { get; set; }     // Matches "matchConfidence"
        public string MatchReason { get; set; }      // Matches "matchReason"
    }

    public class DashboardViewModel
    {
        public SearchViewModel SearchModel { get; set; } = new();
        public PriceComparisonResult? Result { get; set; }
        public string SortOrder { get; set; } = "price_asc";
        public List<ProductResult> DisplayProducts { get; set; } = new();
    }
}