using PakistanTourPlanner.Models;

namespace PakistanTourPlanner.Data;

public static class SeedData
{
    public static List<Location> GetLocations() => new()
    {
        // ── SWAT VALLEY ──────────────────────────────────────────────────────
        new Location
        {
            Name = "Kalam Valley",
            Region = "Swat", Province = "KPK",
            Description = "A breathtaking valley at 2000m nestled between towering mountains with crystal-clear Swat River. Famous for dense forests, meadows, and cool summers.",
            WeatherType = "Cloudy", AvgTemperatureJune = 18, IsHumid = false, IsCold = true, HasRainInJune = true, IsSunnyInJune = false, IsCloudyInJune = true,
            RoadCondition = "Good", Accessible4x4Only = false, AccessibleByCar = true, AccessibleByBike = true, AccessibleOnFoot = false,
            CrowdLevel = "Moderate",
            DistanceFromIslamabadKm = 330, DriveTimeFromIslamabad = "7-8 hrs",
            TrekDifficulty = "Easy", TrekDurationHours = "1-3 hrs local trails",
            LandscapeType = "Valley", Altitude = 2000, BestFor = "Families, Photography",
            NearestCity = "Kalam Town", TipsForJune = "Carry light jacket. Rivers are full from snowmelt — stunning views. Book hotels early as June is peak season."
        },
        new Location
        {
            Name = "Mahodand Lake",
            Region = "Swat / Ushu", Province = "KPK",
            Description = "A pristine high-altitude glacial lake at 2882m surrounded by snow-capped peaks and lush green meadows. One of Pakistan's most scenic spots.",
            WeatherType = "Mixed", AvgTemperatureJune = 12, IsHumid = false, IsCold = true, HasRainInJune = true, IsSunnyInJune = true, IsCloudyInJune = true,
            RoadCondition = "Rough", Accessible4x4Only = true, AccessibleByCar = false, AccessibleByBike = false, AccessibleOnFoot = true,
            CrowdLevel = "Low",
            DistanceFromIslamabadKm = 370, DriveTimeFromIslamabad = "9-10 hrs",
            TrekDifficulty = "Moderate", TrekDurationHours = "4-5 hrs from Kalam",
            LandscapeType = "Lake", Altitude = 2882, BestFor = "Adventure, Photography, Solo",
            NearestCity = "Kalam", TipsForJune = "Snow may still cover parts of trail. Jeep required from Kalam. Carry warm clothes — temperature drops sharply at night."
        },
        new Location
        {
            Name = "Ushu Forest",
            Region = "Swat", Province = "KPK",
            Description = "Thick pine and deodar cedar forest along the Ushu stream. Perfect for peaceful walks, picnics and bird watching.",
            WeatherType = "Cloudy", AvgTemperatureJune = 16, IsHumid = false, IsCold = false, HasRainInJune = true, IsSunnyInJune = false, IsCloudyInJune = true,
            RoadCondition = "Good", Accessible4x4Only = false, AccessibleByCar = true, AccessibleByBike = true, AccessibleOnFoot = true,
            CrowdLevel = "Low",
            DistanceFromIslamabadKm = 345, DriveTimeFromIslamabad = "7-8 hrs",
            TrekDifficulty = "Easy", TrekDurationHours = "1-2 hrs",
            LandscapeType = "Forest", Altitude = 2100, BestFor = "Families, Couples",
            NearestCity = "Kalam", TipsForJune = "Ideal for evening walks. Very green in June after spring rains."
        },
        new Location
        {
            Name = "Gabral Valley",
            Region = "Swat", Province = "KPK",
            Description = "A less-explored side valley off Kalam, with dramatic cliffs, waterfalls, and almost no tourist crowds.",
            WeatherType = "Mixed", AvgTemperatureJune = 15, IsHumid = false, IsCold = true, HasRainInJune = true, IsSunnyInJune = true, IsCloudyInJune = true,
            RoadCondition = "Rough", Accessible4x4Only = true, AccessibleByCar = false, AccessibleByBike = false, AccessibleOnFoot = true,
            CrowdLevel = "Solitary",
            DistanceFromIslamabadKm = 355, DriveTimeFromIslamabad = "8-9 hrs",
            TrekDifficulty = "Moderate", TrekDurationHours = "3-5 hrs",
            LandscapeType = "Valley", Altitude = 2300, BestFor = "Solo, Adventure",
            NearestCity = "Kalam", TipsForJune = "Very few tourists. Local guide recommended. Stunning waterfalls active in June."
        },
        new Location
        {
            Name = "Miandam Valley",
            Region = "Swat", Province = "KPK",
            Description = "A beautiful sub-valley of Swat known for terraced fields, fruit orchards, and moderate climate. Great for a relaxed retreat.",
            WeatherType = "Sunny", AvgTemperatureJune = 22, IsHumid = false, IsCold = false, HasRainInJune = false, IsSunnyInJune = true, IsCloudyInJune = false,
            RoadCondition = "Good", Accessible4x4Only = false, AccessibleByCar = true, AccessibleByBike = true, AccessibleOnFoot = true,
            CrowdLevel = "Low",
            DistanceFromIslamabadKm = 270, DriveTimeFromIslamabad = "5-6 hrs",
            TrekDifficulty = "Easy", TrekDurationHours = "1-3 hrs",
            LandscapeType = "Valley", Altitude = 1700, BestFor = "Families, Couples",
            NearestCity = "Miandam Town", TipsForJune = "Comfortable temperatures. Fruit season begins. Less crowded than Kalam."
        },
        new Location
        {
            Name = "Bahrain Swat",
            Region = "Swat", Province = "KPK",
            Description = "A riverside town on the Swat River with colorful bazaars, fresh trout restaurants, and gateway to upper Swat valleys.",
            WeatherType = "Sunny", AvgTemperatureJune = 24, IsHumid = false, IsCold = false, HasRainInJune = false, IsSunnyInJune = true, IsCloudyInJune = false,
            RoadCondition = "Excellent", Accessible4x4Only = false, AccessibleByCar = true, AccessibleByBike = true, AccessibleOnFoot = true,
            CrowdLevel = "Moderate",
            DistanceFromIslamabadKm = 285, DriveTimeFromIslamabad = "5-6 hrs",
            TrekDifficulty = "Easy", TrekDurationHours = "Riverside walks 30-60 mins",
            LandscapeType = "River", Altitude = 1300, BestFor = "Families, Couples",
            NearestCity = "Bahrain Town", TipsForJune = "Good stop between Mingora and Kalam. Try fresh trout at local restaurants."
        },

        // ── KAGHAN & NARAN ────────────────────────────────────────────────────
        new Location
        {
            Name = "Naran Valley",
            Region = "Kaghan", Province = "KPK",
            Description = "Famous valley at 2409m known for the iconic Saif-ul-Malook Lake, with fast-flowing Kunhar River and alpine meadows.",
            WeatherType = "Mixed", AvgTemperatureJune = 16, IsHumid = false, IsCold = true, HasRainInJune = true, IsSunnyInJune = true, IsCloudyInJune = true,
            RoadCondition = "Good", Accessible4x4Only = false, AccessibleByCar = true, AccessibleByBike = true, AccessibleOnFoot = false,
            CrowdLevel = "High",
            DistanceFromIslamabadKm = 240, DriveTimeFromIslamabad = "5-6 hrs",
            TrekDifficulty = "Moderate", TrekDurationHours = "2-4 hrs",
            LandscapeType = "Valley", Altitude = 2409, BestFor = "Families, Photography",
            NearestCity = "Naran Town", TipsForJune = "Very crowded in peak June. Book 2-3 months ahead. Jeep needed for Saif-ul-Malook."
        },
        new Location
        {
            Name = "Saif-ul-Malook Lake",
            Region = "Kaghan", Province = "KPK",
            Description = "Legendary glacial lake at 3224m surrounded by three peaks. Named after a prince in Punjabi folklore. One of Pakistan's most photographed lakes.",
            WeatherType = "Mixed", AvgTemperatureJune = 8, IsHumid = false, IsCold = true, HasRainInJune = true, IsSunnyInJune = true, IsCloudyInJune = true,
            RoadCondition = "Rough", Accessible4x4Only = true, AccessibleByCar = false, AccessibleByBike = false, AccessibleOnFoot = true,
            CrowdLevel = "Very High",
            DistanceFromIslamabadKm = 260, DriveTimeFromIslamabad = "6-7 hrs + 1hr jeep",
            TrekDifficulty = "Easy", TrekDurationHours = "2-3 hrs trek or 1hr jeep",
            LandscapeType = "Lake", Altitude = 3224, BestFor = "Photography, Couples",
            NearestCity = "Naran", TipsForJune = "Extremely crowded in June. Visit early morning 6-7am to beat crowds. Very cold at night — warm gear essential."
        },
        new Location
        {
            Name = "Lulusar Lake",
            Region = "Kaghan", Province = "KPK",
            Description = "A stunning high-altitude lake near Babusar Top at 3410m. Mirror-like surface reflects surrounding mountains. Less crowded than Saif-ul-Malook.",
            WeatherType = "Cloudy", AvgTemperatureJune = 7, IsHumid = false, IsCold = true, HasRainInJune = true, IsSunnyInJune = false, IsCloudyInJune = true,
            RoadCondition = "Good", Accessible4x4Only = false, AccessibleByCar = true, AccessibleByBike = false, AccessibleOnFoot = true,
            CrowdLevel = "Low",
            DistanceFromIslamabadKm = 275, DriveTimeFromIslamabad = "6-7 hrs",
            TrekDifficulty = "Easy", TrekDurationHours = "30-60 mins around lake",
            LandscapeType = "Lake", Altitude = 3410, BestFor = "Photography, Solo",
            NearestCity = "Naran", TipsForJune = "Road opens mid-June from Naran. Check road status before traveling. Much quieter than Saif-ul-Malook."
        },
        new Location
        {
            Name = "Shogran",
            Region = "Kaghan", Province = "KPK",
            Description = "Hill station with panoramic views of Makra Peak and Mala Faces Peaks. Famous for strawberry fields and pine forests.",
            WeatherType = "Mixed", AvgTemperatureJune = 18, IsHumid = false, IsCold = false, HasRainInJune = true, IsSunnyInJune = true, IsCloudyInJune = true,
            RoadCondition = "Good", Accessible4x4Only = false, AccessibleByCar = true, AccessibleByBike = true, AccessibleOnFoot = true,
            CrowdLevel = "Moderate",
            DistanceFromIslamabadKm = 190, DriveTimeFromIslamabad = "4-5 hrs",
            TrekDifficulty = "Easy", TrekDurationHours = "1-4 hrs",
            LandscapeType = "Meadow", Altitude = 2362, BestFor = "Families, Couples, Photography",
            NearestCity = "Balakot", TipsForJune = "Fresh strawberries available. Cable car to Siri Paye meadow. Moderate crowds — weekdays quieter."
        },

        // ── GILGIT-BALTISTAN ─────────────────────────────────────────────────
        new Location
        {
            Name = "Fairy Meadows",
            Region = "Diamer", Province = "Gilgit-Baltistan",
            Description = "A magical grassy plateau at 3300m with direct view of Nanga Parbat — the world's 9th highest mountain. One of Pakistan's most iconic viewpoints.",
            WeatherType = "Mixed", AvgTemperatureJune = 14, IsHumid = false, IsCold = true, HasRainInJune = false, IsSunnyInJune = true, IsCloudyInJune = true,
            RoadCondition = "Off-Road", Accessible4x4Only = true, AccessibleByCar = false, AccessibleByBike = false, AccessibleOnFoot = true,
            CrowdLevel = "Low",
            DistanceFromIslamabadKm = 560, DriveTimeFromIslamabad = "10-12 hrs",
            TrekDifficulty = "Moderate", TrekDurationHours = "3-4 hrs uphill trek",
            LandscapeType = "Meadow", Altitude = 3300, BestFor = "Adventure, Photography, Solo",
            NearestCity = "Raikot Bridge", TipsForJune = "Jeep to Tatu Village then 3-4hr trek. Best Nanga Parbat views in June before monsoon cloud. Camping available."
        },
        new Location
        {
            Name = "Naltar Valley",
            Region = "Gilgit", Province = "Gilgit-Baltistan",
            Description = "Famous for tri-colored Naltar Lakes and dense pine forests. Pakistan's top ski resort in winter, stunning meadows in summer.",
            WeatherType = "Sunny", AvgTemperatureJune = 15, IsHumid = false, IsCold = false, HasRainInJune = false, IsSunnyInJune = true, IsCloudyInJune = false,
            RoadCondition = "Rough", Accessible4x4Only = true, AccessibleByCar = false, AccessibleByBike = false, AccessibleOnFoot = true,
            CrowdLevel = "Low",
            DistanceFromIslamabadKm = 680, DriveTimeFromIslamabad = "12-13 hrs",
            TrekDifficulty = "Moderate", TrekDurationHours = "3-5 hrs to upper lakes",
            LandscapeType = "Lake", Altitude = 2898, BestFor = "Adventure, Photography",
            NearestCity = "Gilgit City", TipsForJune = "Fly Islamabad-Gilgit (45 min) then 3hr jeep. Lakes are blue-green in June. Much less crowded than Swat."
        },
        new Location
        {
            Name = "Hunza Valley",
            Region = "Hunza", Province = "Gilgit-Baltistan",
            Description = "A legendary valley surrounded by Rakaposhi, Ultar Sar and Lady Finger peaks. Famous for apricot orchards, ancient Baltit Fort, and longevity of locals.",
            WeatherType = "Sunny", AvgTemperatureJune = 22, IsHumid = false, IsCold = false, HasRainInJune = false, IsSunnyInJune = true, IsCloudyInJune = false,
            RoadCondition = "Excellent", Accessible4x4Only = false, AccessibleByCar = true, AccessibleByBike = true, AccessibleOnFoot = true,
            CrowdLevel = "Moderate",
            DistanceFromIslamabadKm = 900, DriveTimeFromIslamabad = "14-16 hrs via KKH",
            TrekDifficulty = "Easy", TrekDurationHours = "Various 1-8 hrs options",
            LandscapeType = "Valley", Altitude = 2438, BestFor = "Families, Couples, Photography",
            NearestCity = "Karimabad", TipsForJune = "Apricot season peaks in June — don't miss fresh apricots. Fly to Gilgit for shorter journey. Baltit Fort and Eagle's Nest viewpoint are must-visits."
        },

        // ── AZAD KASHMIR ─────────────────────────────────────────────────────
        new Location
        {
            Name = "Neelum Valley",
            Region = "Neelum", Province = "Azad Kashmir",
            Description = "A stunning valley running 240km along the Neelum River. Dotted with waterfalls, dense forests, and remote villages. One of Pakistan's most scenic drives.",
            WeatherType = "Mixed", AvgTemperatureJune = 20, IsHumid = true, IsCold = false, HasRainInJune = true, IsSunnyInJune = true, IsCloudyInJune = true,
            RoadCondition = "Fair", Accessible4x4Only = false, AccessibleByCar = true, AccessibleByBike = true, AccessibleOnFoot = false,
            CrowdLevel = "Moderate",
            DistanceFromIslamabadKm = 175, DriveTimeFromIslamabad = "4-5 hrs",
            TrekDifficulty = "Easy", TrekDurationHours = "Various",
            LandscapeType = "Valley", Altitude = 1500, BestFor = "Families, Photography",
            NearestCity = "Muzaffarabad", TipsForJune = "June is lush green season. Ratti Gali Lake is the crown jewel — 4x4 needed. Carry NOC permit for upper valley areas."
        },
        new Location
        {
            Name = "Ratti Gali Lake",
            Region = "Neelum", Province = "Azad Kashmir",
            Description = "A remote glacial lake at 3700m accessible by jeep + trek. Crystal blue waters against dramatic rocky peaks. One of AJK's hidden gems.",
            WeatherType = "Mixed", AvgTemperatureJune = 9, IsHumid = false, IsCold = true, HasRainInJune = true, IsSunnyInJune = true, IsCloudyInJune = true,
            RoadCondition = "Rough", Accessible4x4Only = true, AccessibleByCar = false, AccessibleByBike = false, AccessibleOnFoot = true,
            CrowdLevel = "Low",
            DistanceFromIslamabadKm = 220, DriveTimeFromIslamabad = "6-7 hrs",
            TrekDifficulty = "Moderate", TrekDurationHours = "3-4 hrs",
            LandscapeType = "Lake", Altitude = 3700, BestFor = "Adventure, Photography, Solo",
            NearestCity = "Dowarian", TipsForJune = "Best visited late June. Carry NOC from Neelum Valley. Camping at lakeside is magical. Very few tourists."
        },
        new Location
        {
            Name = "Shounter Valley",
            Region = "Neelum", Province = "Azad Kashmir",
            Description = "A remote valley deep in Neelum with dense forest, alpine meadows and a beautiful lake. One of the least visited places in AJK.",
            WeatherType = "Mixed", AvgTemperatureJune = 14, IsHumid = false, IsCold = true, HasRainInJune = true, IsSunnyInJune = false, IsCloudyInJune = true,
            RoadCondition = "Rough", Accessible4x4Only = true, AccessibleByCar = false, AccessibleByBike = false, AccessibleOnFoot = true,
            CrowdLevel = "Solitary",
            DistanceFromIslamabadKm = 250, DriveTimeFromIslamabad = "7-8 hrs",
            TrekDifficulty = "Hard", TrekDurationHours = "5-7 hrs",
            LandscapeType = "Valley", Altitude = 2800, BestFor = "Solo, Adventure",
            NearestCity = "Kel", TipsForJune = "Extremely remote. Experienced guide essential. NOC required. Reward is total solitude and pristine nature."
        },

        // ── NORTHERN AREAS ────────────────────────────────────────────────────
        new Location
        {
            Name = "Kumrat Valley",
            Region = "Dir Upper", Province = "KPK",
            Description = "A hidden paradise known as the 'Kalam of Dir'. Dense pine forests, waterfalls and the Panjkora River. Less commercialized than Swat.",
            WeatherType = "Mixed", AvgTemperatureJune = 17, IsHumid = false, IsCold = false, HasRainInJune = true, IsSunnyInJune = true, IsCloudyInJune = true,
            RoadCondition = "Rough", Accessible4x4Only = true, AccessibleByCar = false, AccessibleByBike = false, AccessibleOnFoot = true,
            CrowdLevel = "Low",
            DistanceFromIslamabadKm = 320, DriveTimeFromIslamabad = "8-9 hrs",
            TrekDifficulty = "Easy", TrekDurationHours = "1-4 hrs",
            LandscapeType = "Valley", Altitude = 1900, BestFor = "Adventure, Photography, Families",
            NearestCity = "Dir Town", TipsForJune = "Jeep required after Dir. Road opens fully in June. Jandool waterfall is spectacular in June high water."
        },
        new Location
        {
            Name = "Keran Valley",
            Region = "Neelum", Province = "Azad Kashmir",
            Description = "A valley town on Neelum River with views across to Indian-administered Kashmir. Lush terraced fields and cold river beaches.",
            WeatherType = "Sunny", AvgTemperatureJune = 22, IsHumid = true, IsCold = false, HasRainInJune = false, IsSunnyInJune = true, IsCloudyInJune = false,
            RoadCondition = "Fair", Accessible4x4Only = false, AccessibleByCar = true, AccessibleByBike = true, AccessibleOnFoot = true,
            CrowdLevel = "Low",
            DistanceFromIslamabadKm = 200, DriveTimeFromIslamabad = "5-6 hrs",
            TrekDifficulty = "Easy", TrekDurationHours = "1-2 hrs riverside",
            LandscapeType = "River", Altitude = 1000, BestFor = "Families, Couples",
            NearestCity = "Keran Town", TipsForJune = "Warm and green in June. Good as a stop within Neelum Valley road trip."
        },
        new Location
        {
            Name = "Attabad Lake",
            Region = "Hunza", Province = "Gilgit-Baltistan",
            Description = "A turquoise lake formed in 2010 after a massive landslide blocked the Hunza River. Now a stunning landmark with dramatic azure-blue color.",
            WeatherType = "Sunny", AvgTemperatureJune = 24, IsHumid = false, IsCold = false, HasRainInJune = false, IsSunnyInJune = true, IsCloudyInJune = false,
            RoadCondition = "Excellent", Accessible4x4Only = false, AccessibleByCar = true, AccessibleByBike = true, AccessibleOnFoot = true,
            CrowdLevel = "Moderate",
            DistanceFromIslamabadKm = 870, DriveTimeFromIslamabad = "13-15 hrs",
            TrekDifficulty = "Easy", TrekDurationHours = "Boat rides 30-60 mins",
            LandscapeType = "Lake", Altitude = 2638, BestFor = "Families, Photography, Couples",
            NearestCity = "Gulmit", TipsForJune = "Deepest turquoise color in sunny weather. Boat tours available. Stop en route to Hunza."
        },
    };
}
