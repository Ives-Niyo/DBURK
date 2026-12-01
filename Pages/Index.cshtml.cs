using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;

namespace DBURK.Pages;

// 1. Your existing MatchCard class
public class MatchCard
{
    public string League { get; set; } = "";
    public string Team1 { get; set; } = "";
    public string Team2 { get; set; } = "";
    public string MatchTime { get; set; } = "";
    public string Score1 { get; set; } = "0";
    public string Score2 { get; set; } = "0";
    public double OddV1 { get; set; }
    public double OddX { get; set; }
    public double OddV2 { get; set; }
    public string ExtraMarkets { get; set; } = "";
}

// 2. NEW: Create a class specifically for your slider images
public class Banner
{
    public int Id { get; set; }
    public string ImageUrl { get; set; } = "";
    public string Title { get; set; } = "";
}

public class IndexModel : PageModel
{
    // Your existing Live Matches list
    public List<MatchCard> LiveMatches { get; set; } = new List<MatchCard>();

    // 3. NEW: Add a list to hold the banner images
    public List<Banner> Banners { get; set; } = new List<Banner>();

    public string Message { get; set; } = "";

    public void OnGet()
    {
        // --- POPULATE MATCHES (What you already had) ---
        LiveMatches = new List<MatchCard>
        {
            new MatchCard { League = "Championnat du Japon", Team1 = "Mito Holly Hock", Team2 = "Kawasaki Frontale", MatchTime = "1ère mi-temps, 16 minutes", Score1 = "1", Score2 = "0", OddV1 = 4.03, OddX = 3.28, OddV2 = 2.005, ExtraMarkets = "+611" },
            new MatchCard { League = "Corée du Sud. K Ligue 1", Team1 = "Jeonbuk Hyundai Motors", Team2 = "Séoul", MatchTime = "2ème mi-temps, 92 minutes", Score1 = "1", Score2 = "1", OddV1 = 19.1, OddX = 1.11, OddV2 = 10.1, ExtraMarkets = "+18" },
            new MatchCard { League = "Corée du Sud. K Ligue 1", Team1 = "Ulsan Hyundai", Team2 = "Incheon United", MatchTime = "2ème mi-temps, 93 minutes", Score1 = "2", Score2 = "1", OddV1 = 1.05, OddX = 11.0, OddV2 = 201.0, ExtraMarkets = "+35" },
            new MatchCard { League = "UEFA Champions League", Team1 = "Real Madrid", Team2 = "Man City", MatchTime = "1ère mi-temps, 34 minutes", Score1 = "0", Score2 = "0", OddV1 = 2.45, OddX = 3.40, OddV2 = 2.85, ExtraMarkets = "+1250" }
        };

        // --- 4. NEW: POPULATE BANNERS FOR THE SLIDER ---
        Banners = new List<Banner>
        {
            new Banner { Id = 1, ImageUrl = "https://placehold.co/1200x300/0f172a/ffffff?text=GO+ROSH", Title = "Go Rosh" },
            new Banner { Id = 2, ImageUrl = "https://placehold.co/1200x300/1e293b/ffffff?text=WINNING+FIVE", Title = "Winning Five" },
            new Banner { Id = 3, ImageUrl = "https://placehold.co/1200x300/020617/ffffff?text=THIRD+BANNER", Title = "Promo Special" }
        };
    }

    public void OnPost()
    {
        Message = "Hello from C#! The button called the ASP.NET Core backend.";
    }
}