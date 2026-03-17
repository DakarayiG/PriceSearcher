using PriceCompareMVC.Models;

namespace PriceCompareMVC.Services
{
    public interface IPriceComparisonService
    {
        Task<PriceComparisonResult> ComparePricesAsync(string productQuery, string country);
    }
}