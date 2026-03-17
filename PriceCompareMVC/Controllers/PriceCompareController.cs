using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using PriceCompareMVC.Models;
using PriceCompareMVC.Services;

namespace PriceCompareMVC.Controllers
{
    public class PriceCompareController : Controller
    {
        private readonly IPriceComparisonService _priceService;
        private readonly ILogger<PriceCompareController> _logger;

        public PriceCompareController(
            IPriceComparisonService priceService,
            ILogger<PriceCompareController> logger)
        {
            _priceService = priceService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var viewModel = new DashboardViewModel
            {
                SearchModel = new SearchViewModel
                {
                    ResultsToShow = 50
                }
            };

            // ✅ FIX: Read results from Session if available
            var cachedResults = HttpContext.Session.GetString("SearchResults");
            if (!string.IsNullOrEmpty(cachedResults))
            {
                try
                {
                    var cachedViewModel = JsonConvert.DeserializeObject<DashboardViewModel>(cachedResults);
                    if (cachedViewModel != null)
                    {
                        return View(cachedViewModel);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to deserialize cached search results");
                }
            }

            return View(viewModel);
        }

        [HttpPost]
        public IActionResult StartSearch(DashboardViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", viewModel);
            }

            // Clear any previous results
            HttpContext.Session.Remove("SearchResults");

            // Store search parameters in Session
            HttpContext.Session.SetString("ProductQuery", viewModel.SearchModel.ProductQuery);
            HttpContext.Session.SetString("Country", viewModel.SearchModel.Country);
            HttpContext.Session.SetInt32("ResultsToShow", viewModel.SearchModel.ResultsToShow);
            HttpContext.Session.SetString("SearchInProgress", "true");

            _logger.LogInformation($"Starting background search for: {viewModel.SearchModel.ProductQuery} in {viewModel.SearchModel.Country}");

            return RedirectToAction("SearchStatus");
        }

        [HttpGet]
        public IActionResult SearchStatus()
        {
            var productQuery = HttpContext.Session.GetString("ProductQuery");
            var country = HttpContext.Session.GetString("Country");
            var resultsToShow = HttpContext.Session.GetInt32("ResultsToShow") ?? 50;

            if (string.IsNullOrEmpty(productQuery) || string.IsNullOrEmpty(country))
            {
                _logger.LogError("Search parameters not found in session");
                return RedirectToAction("Index");
            }

            var viewModel = new DashboardViewModel
            {
                SearchModel = new SearchViewModel
                {
                    ProductQuery = productQuery,
                    Country = country,
                    ResultsToShow = resultsToShow
                }
            };

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> GetSearchResult()
        {
            var productQuery = HttpContext.Session.GetString("ProductQuery");
            var country = HttpContext.Session.GetString("Country");
            var resultsToShow = HttpContext.Session.GetInt32("ResultsToShow") ?? 50;

            if (string.IsNullOrEmpty(productQuery) || string.IsNullOrEmpty(country))
            {
                return Json(new { status = "error", message = "Search parameters not found" });
            }

            try
            {
                _logger.LogInformation($"Getting search results for: {productQuery} in {country}");

                var result = await _priceService.ComparePricesAsync(productQuery, country);

                if (result?.Success == true && result.Results != null && result.Results.Any())
                {
                    var displayProducts = result.Results
                        .Where(p => p.Price > 0)
                        .OrderBy(p => p.Price)
                        .Take(resultsToShow)
                        .ToList();

                    var viewModel = new DashboardViewModel
                    {
                        SearchModel = new SearchViewModel
                        {
                            ProductQuery = productQuery,
                            Country = country,
                            ResultsToShow = resultsToShow
                        },
                        Result = result,
                        DisplayProducts = displayProducts,
                        SortOrder = "price_asc"
                    };

                    // ✅ FIX: Store results in Session (not TempData) so Index can read them
                    HttpContext.Session.SetString("SearchResults", JsonConvert.SerializeObject(viewModel));
                    HttpContext.Session.Remove("SearchInProgress");

                    // ✅ FIX: Return just "/PriceCompare" — Index will read from Session
                    return Json(new
                    {
                        status = "completed",
                        redirectUrl = Url.Action("Index", "PriceCompare")
                    });
                }
                else
                {
                    return Json(new
                    {
                        status = "error",
                        message = result == null
                            ? "Service unavailable"
                            : result.Results == null || !result.Results.Any()
                                ? $"No products found for \"{productQuery}\" in {country}"
                                : "API returned an error"
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting search results");
                return Json(new { status = "error", message = "Search failed: " + ex.Message });
            }
        }

        [HttpPost]
        public IActionResult Sort(DashboardViewModel viewModel, string sortOrder)
        {
            if (viewModel.Result?.Results == null)
            {
                return RedirectToAction("Index");
            }

            viewModel.SortOrder = sortOrder;

            viewModel.DisplayProducts = sortOrder switch
            {
                "price_desc" => viewModel.Result.Results
                    .Where(p => p.Price > 0)
                    .OrderByDescending(p => p.Price)
                    .Take(50)
                    .ToList(),

                "name_asc" => viewModel.Result.Results
                    .Where(p => p.Price > 0)
                    .OrderBy(p => p.ProductName)
                    .Take(50)
                    .ToList(),

                "confidence_desc" => viewModel.Result.Results
                    .Where(p => p.Price > 0)
                    .OrderByDescending(p => p.MatchConfidence)
                    .ThenBy(p => p.Price)
                    .Take(50)
                    .ToList(),

                _ => viewModel.Result.Results
                    .Where(p => p.Price > 0)
                    .OrderBy(p => p.Price)
                    .Take(50)
                    .ToList()
            };

            return View("Index", viewModel);
        }

        // ✅ Optional: Clear results and start a new search
        [HttpGet]
        public IActionResult NewSearch()
        {
            HttpContext.Session.Remove("SearchResults");
            HttpContext.Session.Remove("ProductQuery");
            HttpContext.Session.Remove("Country");
            HttpContext.Session.Remove("ResultsToShow");
            HttpContext.Session.Remove("SearchInProgress");
            return RedirectToAction("Index");
        }
    }
}