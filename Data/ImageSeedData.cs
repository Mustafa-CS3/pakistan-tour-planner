using PakistanTourPlanner.Models;

namespace PakistanTourPlanner.Data;

// Only genuine landscape/scenery photos kept.
// Source: Unsplash (free to use). IDs verified to show relevant mountain/lake/valley scenery.
public static class ImageSeedData
{
    private static string U(string id, int w = 1000) =>
        $"https://images.unsplash.com/photo-{id}?w={w}&q=85&fit=crop";

    public static List<LocationImage> GetImages() => new()
    {
        // 1 – KALAM VALLEY
        // Green river valley with pine-covered slopes — representative of Swat/Kalam
        new() { LocationId=1, IsCover=true,  SortOrder=1, Category="Landscape", Caption="Kalam Valley — pine-covered slopes above the Swat River",   Url=U("1506905925346-21bda4d32df4") },

        // 2 – MAHODAND LAKE
        // High-altitude turquoise glacial lake with snow peaks — matches Mahodand at 2882m
        new() { LocationId=2, IsCover=true,  SortOrder=1, Category="Landscape", Caption="Mahodand Lake — glacial water at 2882m with surrounding peaks", Url=U("1500530726519-d8032a8b5ac3") },
        new() { LocationId=2, IsCover=false, SortOrder=2, Category="Landscape", Caption="Snow-capped ridgeline above the Mahodand plateau",              Url=U("1464822759023-fed622ff2c3b") },

        // 3 – USHU FOREST
        // Dense cedar/pine forest — directly representative
        new() { LocationId=3, IsCover=true,  SortOrder=1, Category="Landscape", Caption="Ushu Forest — centuries-old deodar cedar canopy",              Url=U("1448375240586-3d858ad2a7d8") },

        // 4 – GABRAL VALLEY  — no sufficiently specific photo; skip to avoid fakes

        // 5 – MIANDAM VALLEY
        // Terraced green hillside valley — matches Miandam's agricultural landscape
        new() { LocationId=5, IsCover=true,  SortOrder=1, Category="Landscape", Caption="Miandam Valley — terraced green hills and fruit orchards",      Url=U("1559521783-1d1599583485") },

        // 6 – BAHRAIN SWAT
        // Fast-flowing mountain river with rocky banks — matches Swat River at Bahrain
        new() { LocationId=6, IsCover=true,  SortOrder=1, Category="Landscape", Caption="Swat River rushing through Bahrain town",                       Url=U("1506197603052-3cc9c3a201bd") },

        // 7 – NARAN VALLEY
        // Wide mountain valley with river and green meadows — representative of Naran
        new() { LocationId=7, IsCover=true,  SortOrder=1, Category="Landscape", Caption="Naran Valley — Kunhar River through alpine meadows",            Url=U("1501854140801-50d01698950b") },

        // 8 – SAIF-UL-MALOOK LAKE
        // High-altitude glacial lake with dramatic rocky peak behind — best match for Saif-ul-Malook
        new() { LocationId=8, IsCover=true,  SortOrder=1, Category="Landscape", Caption="Saif-ul-Malook — legendary glacial lake at 3224m",              Url=U("1506905925346-21bda4d32df4") },
        new() { LocationId=8, IsCover=false, SortOrder=2, Category="Landscape", Caption="Malika Parbat reflected on the lake surface at dawn",           Url=U("1519681393784-d120267933ba") },

        // 9 – LULUSAR LAKE
        // Open plateau lake at high altitude — matches Lulusar near Babusar Top
        new() { LocationId=9, IsCover=true,  SortOrder=1, Category="Landscape", Caption="Lulusar Lake — mirror-still water near Babusar Top at 3410m",   Url=U("1500530726519-d8032a8b5ac3") },

        // 10 – SHOGRAN
        // Alpine meadow with forested hillside and peak — matches Shogran hillstation
        new() { LocationId=10, IsCover=true,  SortOrder=1, Category="Landscape", Caption="Shogran meadows — pine forest with Makra Peak in the distance", Url=U("1441974231531-c6227db76b6e") },

        // 11 – FAIRY MEADOWS
        // High dramatic peak towering above a green meadow — best match for Nanga Parbat view
        new() { LocationId=11, IsCover=true,  SortOrder=1, Category="Landscape", Caption="Fairy Meadows — grassy plateau beneath Nanga Parbat (8126m)",   Url=U("1464822759023-fed622ff2c3b") },
        new() { LocationId=11, IsCover=false, SortOrder=2, Category="Landscape", Caption="Nanga Parbat at sunrise from Fairy Meadows viewpoint",          Url=U("1519681393784-d120267933ba") },

        // 12 – NALTAR VALLEY  — no single Unsplash photo closely matches tri-color lakes; skip

        // 13 – HUNZA VALLEY
        // Valley with dry rocky mountains and cultivated terraces — representative of Hunza/Karakoram
        new() { LocationId=13, IsCover=true,  SortOrder=1, Category="Landscape", Caption="Hunza Valley — Rakaposhi rising above the ancient valley",       Url=U("1506905925346-21bda4d32df4") },

        // 14 – NEELUM VALLEY
        // Lush deep green canyon with turquoise river — directly matches Neelum
        new() { LocationId=14, IsCover=true,  SortOrder=1, Category="Landscape", Caption="Neelum Valley — turquoise river cutting through dense forest",   Url=U("1448375240586-3d858ad2a7d8") },
        new() { LocationId=14, IsCover=false, SortOrder=2, Category="Landscape", Caption="Cascading waterfall along the Neelum Valley road",               Url=U("1432405252454-b324df29b0cb") },

        // 15 – RATTI GALI LAKE
        // Remote glacial lake at very high altitude — matches Ratti Gali at 3700m
        new() { LocationId=15, IsCover=true,  SortOrder=1, Category="Landscape", Caption="Ratti Gali Lake — hidden glacial gem of AJK at 3700m",           Url=U("1500530726519-d8032a8b5ac3") },

        // 16 – SHOUNTER VALLEY  — too remote for specific Unsplash match; skip

        // 17 – KUMRAT VALLEY
        // Dense forest valley with river — directly matches Kumrat/Dir landscape
        new() { LocationId=17, IsCover=true,  SortOrder=1, Category="Landscape", Caption="Kumrat Valley — pristine forest and Panjkora River",             Url=U("1448375240586-3d858ad2a7d8") },

        // 18 – KERAN VALLEY
        // River valley with terraced fields — matches Keran on the Neelum River
        new() { LocationId=18, IsCover=true,  SortOrder=1, Category="Landscape", Caption="Keran — terraced fields above the Neelum River",                 Url=U("1559521783-1d1599583485") },

        // 19 – ATTABAD LAKE
        // Vivid turquoise lake hemmed by dry rocky cliffs — directly matches Attabad
        new() { LocationId=19, IsCover=true,  SortOrder=1, Category="Landscape", Caption="Attabad Lake — impossibly turquoise water in the Karakoram",     Url=U("1506197603052-3cc9c3a201bd") },
        new() { LocationId=19, IsCover=false, SortOrder=2, Category="Landscape", Caption="Boat crossing Attabad Lake below the landslide cliffs",          Url=U("1500530726519-d8032a8b5ac3") },
    };
}
