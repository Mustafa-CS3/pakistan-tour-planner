using PakistanTourPlanner.Models;

namespace PakistanTourPlanner.Data;

/// <summary>
/// Monthly weather seed data for all 19 locations.
/// Regions:
///   KPK (Swat valley): Kalam=1, Mahodand=2, Ushu=3, Gabral=4, Miandam=5, Bahrain=6, Kumrat=17
///   KPK (Kaghan):      Naran=7, SaifulMalook=8, Lulusar=9, Shogran=10
///   KPK (Dir):         (Kumrat=17)
///   Gilgit-Baltistan:  FairyMeadows=11, Naltar=12, Hunza=13, Attabad=19
///   Azad Kashmir:      Neelum=14, RattiGali=15, Shounter=16, Keran=18
/// </summary>
public static class MonthlyWeatherSeedData
{
    private static readonly string[] MonthNames =
        { "", "January", "February", "March", "April", "May", "June",
          "July", "August", "September", "October", "November", "December" };

    // ── helper ────────────────────────────────────────────────────────────
    private static MonthlyWeather W(
        int locationId, int month,
        int temp, string desc,
        bool sunny, bool cloudy, bool rain, bool cold, bool humid,
        string crowd, bool roadOpen, int rating, string note)
        => new MonthlyWeather
        {
            LocationId = locationId,
            Month = month,
            MonthName = MonthNames[month],
            AvgTempC = temp,
            WeatherDescription = desc,
            IsSunny = sunny, IsCloudy = cloudy, HasRain = rain, IsCold = cold, IsHumid = humid,
            CrowdLevel = crowd,
            RoadOpen = roadOpen,
            RecommendedRating = rating,
            MonthNote = note
        };

    public static List<MonthlyWeather> GetWeatherData()
    {
        var list = new List<MonthlyWeather>();

        // ══════════════════════════════════════════════════════════════════
        // 1 – KALAM (KPK, Swat Valley, ~2000 m)
        // ══════════════════════════════════════════════════════════════════
        list.AddRange(new[]
        {
            W(1,1, -2,"Heavy snowfall, roads closed to Ushu/Mahodand", false,false,false,true,false,"Solitary",false,1,"Deep winter. Kalam town accessible but upper valleys buried in snow."),
            W(1,2, -1,"Snow continues, cold and crisp",                 false,false,false,true,false,"Solitary",false,1,"Roads still blocked. Only for winter-photography enthusiasts."),
            W(1,3,  5,"Snow melting, muddy jeep tracks",                false,true ,false,true,false,"Low",     true, 2,"Roads begin to clear. Landscapes stunning but muddy."),
            W(1,4, 10,"Mild spring, blooming wildflowers",              false,true ,true, false,true, "Low",    true, 3,"Beautiful spring bloom. Some rain showers. Good for photography."),
            W(1,5, 16,"Pleasant pre-summer, occasional rain",           true, true ,true, false,true, "Moderate",true,4,"Lush green valley. Some afternoon showers. Comfortable temperatures."),
            W(1,6, 20,"Warm & partly cloudy, early monsoon signals",    true, true ,true, false,false,"High",   true, 4,"Peak pre-monsoon beauty. Busy but manageable. Best weather window."),
            W(1,7, 20,"Heavy monsoon rains, landslide risk",            false,true ,true, false,true, "Moderate",true,2,"Monsoon arrives in force. Roads to Mahodand risky. Beautiful but hazardous."),
            W(1,8, 19,"Monsoon continues, rivers in flood",             false,true ,true, false,true, "Low",    true, 2,"Flash flood warnings common. Only visit with local guidance."),
            W(1,9, 15,"Monsoon withdraws, clear skies returning",       true, false,false,false,false,"Moderate",true,4,"Golden post-monsoon clarity. Green meadows, blue skies. Excellent month."),
            W(1,10,10,"Cool autumn, excellent visibility",              true, false,false,false,false,"Moderate",true,5,"Best month to visit. Snow-free trails, golden foliage, clear skies."),
            W(1,11, 4,"First frost, roads closing",                     false,true ,false,true, false,"Low",   true, 2,"Upper area roads closing. Beautiful autumn colours in early November."),
            W(1,12,-1,"Winter arrives, snow closes upper roads",        false,false,false,true, false,"Solitary",false,1,"Town accessible but valley in deep winter. Cold and isolated."),
        });

        // ══════════════════════════════════════════════════════════════════
        // 2 – MAHODAND LAKE (KPK, Swat, ~2882 m)
        // ══════════════════════════════════════════════════════════════════
        list.AddRange(new[]
        {
            W(2,1, -8,"Frozen lake, deep snow, inaccessible",    false,false,false,true,false,"Solitary",false,1,"Lake completely frozen. Jeep track to Mahodand buried under 3–4 m of snow."),
            W(2,2,-10,"Deepest winter, completely closed",       false,false,false,true,false,"Solitary",false,1,"Coldest month. Absolutely inaccessible."),
            W(2,3, -3,"Still snow-covered, road closed",         false,false,false,true,false,"Solitary",false,1,"Snow melting slowly. Access road still blocked."),
            W(2,4,  4,"Snow melting, track becoming passable",   false,true ,false,true,false,"Solitary",false,2,"Early explorers only. Track muddy and requires high-clearance vehicle."),
            W(2,5, 10,"Cool spring, wildflowers around lake",    false,true ,true, false,true, "Low",   true, 4,"Lake ice-free. Spectacular wildflowers. A hidden gem in May."),
            W(2,6, 14,"Pleasant and clear, peak beauty",         true, false,false,false,false,"Moderate",true,5,"Best month. Crystal-clear lake, lush green surroundings, cool air."),
            W(2,7, 14,"Monsoon hits, jeep track treacherous",    false,true ,true, false,true, "Low",   true, 2,"Monsoon rains make the rough jeep track dangerous. Visit early July only."),
            W(2,8, 13,"Heavy rain, landslide risk on track",     false,true ,true, false,true, "Solitary",false,2,"Track often blocked by landslides. Avoid unless roads confirmed open."),
            W(2,9, 10,"Post-monsoon clarity, stunning lake",     true, false,false,false,false,"Low",   true, 5,"Arguably the best time. Mirror-like lake, zero crowds, perfect weather."),
            W(2,10, 5,"Cool autumn, early snowfall possible",    true, false,false,true, false,"Low",   true, 4,"Wonderful autumn colours. Possible early snowfall adds magic."),
            W(2,11,-1,"First snowfall, road closing",            false,true ,false,true, false,"Solitary",false,1,"Road closes for winter. Last chance visits early November."),
            W(2,12,-7,"Deep winter, inaccessible",               false,false,false,true, false,"Solitary",false,1,"Frozen and completely closed."),
        });

        // ══════════════════════════════════════════════════════════════════
        // 3 – USHU FOREST (KPK, Swat, ~1900 m)
        // ══════════════════════════════════════════════════════════════════
        list.AddRange(new[]
        {
            W(3,1, -2,"Dense snow, forest trails buried",        false,false,false,true,false,"Solitary",false,1,"Cedar forest under thick snow. Road from Kalam to Ushu closed."),
            W(3,2, -2,"Continued snowfall in the forest",        false,false,false,true,false,"Solitary",false,1,"Only accessible on foot from Kalam in good conditions."),
            W(3,3,  5,"Snow melting, misty forest mornings",     false,true ,false,true,false,"Low",     true, 2,"Mystical foggy atmosphere as snow melts. Muddy paths."),
            W(3,4, 10,"Spring bloom, wildflowers carpet forest", false,true ,true, false,true,"Low",     true, 3,"Beautiful spring atmosphere. Light showers keep forest lush."),
            W(3,5, 16,"Green and lush, perfect forest walks",    true, true ,true, false,true,"Moderate",true, 4,"Peak greenery. Tall cedars in full foliage. Comfortable for walks."),
            W(3,6, 20,"Warm summer, popular with families",      true, true ,false,false,false,"High",  true, 4,"Lovely summer. Dense shade from cedars. Busy weekends."),
            W(3,7, 20,"Monsoon rains, lush but humid",           false,true ,true, false,true,"Moderate",true,3,"Rain enhances forest atmosphere. Paths slippery. Still accessible."),
            W(3,8, 19,"Monsoon continues, green and misty",      false,true ,true, false,true,"Low",    true, 3,"Moody forest in monsoon. Fewer visitors. Waterproofs essential."),
            W(3,9, 15,"Clear skies, golden forest light",        true, false,false,false,false,"Moderate",true,5,"Absolutely stunning. Golden afternoon light through cedars. Best visit."),
            W(3,10,10,"Autumn foliage, spectacular colours",     true, false,false,false,false,"Moderate",true,5,"Cedar and deciduous trees turn gold. Arguably best photography month."),
            W(3,11, 4,"Autumn fading, colder evenings",          false,true ,false,true, false,"Low",   true, 2,"Quiet and atmospheric. Some snow possible late November."),
            W(3,12,-1,"Winter, upper track closes",              false,false,false,true, false,"Solitary",false,1,"Forest in winter dormancy. Very cold and quiet."),
        });

        // ══════════════════════════════════════════════════════════════════
        // 4 – GABRAL VALLEY (KPK, Swat, ~2100 m)
        // ══════════════════════════════════════════════════════════════════
        list.AddRange(new[]
        {
            W(4,1, -3,"Snow-covered valley, road closed",        false,false,false,true,false,"Solitary",false,1,"Remote valley completely inaccessible in winter."),
            W(4,2, -3,"Deepest winter conditions",               false,false,false,true,false,"Solitary",false,1,"Inaccessible."),
            W(4,3,  4,"Snow melting slowly",                     false,true ,false,true,false,"Solitary",true, 2,"Access road opens mid-March. Muddy and challenging."),
            W(4,4,  9,"Spring flowers, cool air",                false,true ,true, false,true,"Low",     true, 3,"Remote and peaceful. Spring wildflowers beautiful."),
            W(4,5, 15,"Pleasant, green meadows opening up",      true, true ,true, false,true,"Low",     true, 4,"Lovely pre-summer. Very few tourists. Authentic rural life."),
            W(4,6, 19,"Warm summer, beautiful valley",           true, true ,false,false,false,"Moderate",true,4,"Great conditions. River runs lively. Green meadows."),
            W(4,7, 19,"Monsoon rains, road risks",               false,true ,true, false,true,"Low",     true, 2,"Heavy rain possible. Remote location means limited help if road washes."),
            W(4,8, 18,"Monsoon continues",                       false,true ,true, false,true,"Solitary",true, 2,"Very quiet. Lush but precarious road conditions."),
            W(4,9, 14,"Post-monsoon clarity, outstanding",       true, false,false,false,false,"Low",    true, 5,"Crystal air, green valley, almost no tourists. Magical."),
            W(4,10, 9,"Cool autumn, golden meadows",             true, false,false,false,false,"Low",    true, 4,"Beautiful autumn. Local farmers harvesting crops."),
            W(4,11, 3,"Cold and closing down for winter",        false,true ,false,true, false,"Solitary",true,1,"Road closes late November. Very quiet."),
            W(4,12,-2,"Winter, inaccessible",                    false,false,false,true, false,"Solitary",false,1,"Closed for winter."),
        });

        // ══════════════════════════════════════════════════════════════════
        // 5 – MIANDAM (KPK, Swat, ~1800 m)
        // ══════════════════════════════════════════════════════════════════
        list.AddRange(new[]
        {
            W(5,1,  0,"Cold with snow, limited access",          false,false,false,true,false,"Low",     true, 2,"Miandam town accessible but cold. Orchards bare."),
            W(5,2,  1,"Cold, occasional snowfall",               false,false,false,true,false,"Low",     true, 2,"Quiet winter. Some guesthouses open."),
            W(5,3,  8,"Early spring, fruit trees blooming",      false,true ,true, false,true,"Low",     true, 3,"Apple and cherry blossoms begin. Beautiful but cool."),
            W(5,4, 13,"Spring bloom, lush orchards",             false,true ,true, false,true,"Moderate",true, 4,"Famous orchards in full bloom. Pleasantly cool temperatures."),
            W(5,5, 19,"Pre-summer, very pleasant",               true, true ,false,false,false,"Moderate",true,4,"Ideal temperatures. Green valley. Popular with families."),
            W(5,6, 24,"Warm summer, busy season",                true, false,false,false,false,"High",   true, 3,"Very warm. Peak season crowds. Orchards growing fruit."),
            W(5,7, 23,"Monsoon, rain and humidity",              false,true ,true, false,true,"Moderate",true,2,"Humid with daily showers. Greenest time of year."),
            W(5,8, 22,"Monsoon continues, humid",                false,true ,true, false,true,"Moderate",true,2,"Still humid. Fruit ripening in orchards."),
            W(5,9, 18,"Post-monsoon, clear and cool",            true, false,false,false,false,"High",   true,5,"Apple harvest season. Stalls along road. Excellent weather."),
            W(5,10,13,"Autumn colours, fruit harvest",           true, false,false,false,false,"Moderate",true,5,"Peak fruit season. Stunning autumn foliage. One of the best months."),
            W(5,11, 7,"Autumn fading, orchards bare",            false,true ,false,true, false,"Low",    true, 3,"Quiet and atmospheric. Last chance before winter."),
            W(5,12, 2,"Cold winter, sparse visitors",            false,false,false,true, false,"Solitary",true,2,"Accessible but cold. Orchards completely bare."),
        });

        // ══════════════════════════════════════════════════════════════════
        // 6 – BAHRAIN (KPK, Swat, ~1000 m)
        // ══════════════════════════════════════════════════════════════════
        list.AddRange(new[]
        {
            W(6,1,  5,"Cold and clear, river running low",       false,false,false,true,false,"Low",     true, 2,"Accessible year-round. Swat River calm. Quiet off-season."),
            W(6,2,  6,"Cold, occasional light rain",             false,true ,true, false,false,"Low",    true, 2,"Quiet. Local bazaar open. Cold evenings."),
            W(6,3, 12,"Warming up, spring rains begin",          false,true ,true, false,true,"Low",     true, 3,"River starts to swell. Bazaar lively. Good base camp for Swat exploration."),
            W(6,4, 17,"Warm spring, river flowing fast",         false,true ,true, false,true,"Moderate",true, 3,"Great stop-over. River beautiful with snowmelt."),
            W(6,5, 22,"Pleasant, increasing visitors",           true, true ,false,false,false,"Moderate",true,4,"Good weather. Busy road as gateway to upper Swat."),
            W(6,6, 27,"Hot summer, gateway town busy",           true, false,false,false,false,"Very High",true,3,"Very hot. Packed with tourists heading upvalley. Hot evenings."),
            W(6,7, 26,"Monsoon rains, humid and sticky",         false,true ,true, false,true,"High",    true, 2,"Hot and humid. Monsoon rain brings relief. Road sometimes flooded."),
            W(6,8, 25,"Monsoon continues",                       false,true ,true, false,true,"Moderate",true,2,"Still humid. Watch for flood alerts."),
            W(6,9, 21,"Post-monsoon, pleasant gateway",          true, false,false,false,false,"High",   true,4,"Excellent stop-over weather. River calmer."),
            W(6,10,16,"Autumn cool, quiet town",                 true, false,false,false,false,"Moderate",true,4,"Very pleasant. Good time to visit local bazaar."),
            W(6,11,10,"Cool autumn, very quiet",                 false,true ,false,false,false,"Low",    true, 3,"Quiet but pleasant. Local life resumes."),
            W(6,12, 6,"Cold, river very low",                    false,false,false,true, false,"Low",    true, 2,"Town accessible. Cold evenings. Not a destination month."),
        });

        // ══════════════════════════════════════════════════════════════════
        // 7 – NARAN (KPK, Kaghan, ~2409 m)
        // ══════════════════════════════════════════════════════════════════
        list.AddRange(new[]
        {
            W(7,1, -5,"Snow-covered, road closed from Balakot",  false,false,false,true,false,"Solitary",false,1,"Naran completely shut in winter. Accessible only to locals by foot."),
            W(7,2, -6,"Coldest month, deep snow",                false,false,false,true,false,"Solitary",false,1,"Inaccessible."),
            W(7,3, -1,"Snow melting, road work begins",          false,true ,false,true,false,"Solitary",false,1,"Road crews start clearing. Not accessible to tourists."),
            W(7,4,  6,"Road opens, early visitors arrive",       false,true ,true, true, false,"Low",    true, 3,"Road opens mid-to-late April. Cold but spectacular scenery."),
            W(7,5, 12,"Pleasant spring, waterfalls gushing",     true, true ,true, false,true,"Moderate",true,4,"Superb. Lulusar Road clear. Waterfalls at peak flow. Highly recommended."),
            W(7,6, 16,"Clear and cool, peak beauty",             true, false,false,false,false,"Very High",true,5,"Best weather month. Packed with Pakistani families. Book hotels early."),
            W(7,7, 17,"Heavy monsoon rain, flooding possible",   false,true ,true, false,true,"High",    true, 2,"Monsoon hits Kaghan hard. Kunhar River floods. Road to Saiful Malook often closed."),
            W(7,8, 16,"Monsoon continues, unpredictable",        false,true ,true, false,true,"Moderate",true,2,"Risky roads. Beautiful waterfalls but dangerous conditions."),
            W(7,9, 12,"Monsoon withdraws, superb clarity",       true, false,false,false,false,"Moderate",true,5,"Golden September. Crisp air, green valley, blue sky. Quieter than June."),
            W(7,10, 7,"Cool autumn, golden valley",              true, false,false,false,false,"Low",    true, 4,"Very beautiful. Possible early snowfall. Hotels closing mid-October."),
            W(7,11, 0,"First snow, road closing",                false,true ,false,true, false,"Solitary",true,1,"Hotels closing. Road shuts by mid-November."),
            W(7,12,-4,"Winter, inaccessible",                    false,false,false,true, false,"Solitary",false,1,"Road closed. Inaccessible."),
        });

        // ══════════════════════════════════════════════════════════════════
        // 8 – SAIFUL MALOOK LAKE (KPK, Kaghan, ~3224 m)
        // ══════════════════════════════════════════════════════════════════
        list.AddRange(new[]
        {
            W(8,1,-12,"Frozen lake, completely inaccessible",    false,false,false,true,false,"Solitary",false,1,"Lake frozen solid. Buried under metres of snow."),
            W(8,2,-13,"Deepest winter",                          false,false,false,true,false,"Solitary",false,1,"Inaccessible."),
            W(8,3, -6,"Still snowbound",                         false,false,false,true,false,"Solitary",false,1,"Road to lake still closed."),
            W(8,4, -1,"Road opens with jeeps late April",        false,true ,false,true,false,"Low",     true, 3,"Lake partly frozen. Jeep track open. Dramatic snow scenery."),
            W(8,5,  5,"Cold but stunning, wildflowers begin",    true, true ,false,true,false,"Moderate",true,5,"Spectacular. Surrounded by snow peaks. Clear reflections in lake."),
            W(8,6,  9,"Peak season, clearest skies",             true, false,false,false,false,"Very High",true,5,"Absolutely stunning. Fairy-tale alpine setting. Very crowded."),
            W(8,7, 10,"Monsoon brings clouds, magical mist",     false,true ,true, false,false,"High",   true, 3,"Monsoon clouds create dramatic atmosphere. Access road risky."),
            W(8,8,  9,"Clouds and brief showers",                false,true ,true, false,false,"Moderate",true,3,"Less crowded than June/July. Misty atmosphere beautiful for photography."),
            W(8,9,  6,"Post-monsoon, exceptional clarity",       true, false,false,false,false,"Low",    true, 5,"Perfect mirror reflections. Almost no crowd. Best photography month."),
            W(8,10, 1,"Early winter, closing down",              true, false,false,true, false,"Solitary",true,2,"Very cold. Jeep service ending. Last chance visit."),
            W(8,11,-5,"Road closed",                             false,false,false,true, false,"Solitary",false,1,"Inaccessible."),
            W(8,12,-9,"Deep winter",                             false,false,false,true, false,"Solitary",false,1,"Inaccessible."),
        });

        // ══════════════════════════════════════════════════════════════════
        // 9 – LULUSAR LAKE (KPK, Kaghan, ~3275 m)
        // ══════════════════════════════════════════════════════════════════
        list.AddRange(new[]
        {
            W(9,1,-13,"Deeply frozen, inaccessible",             false,false,false,true,false,"Solitary",false,1,"One of the highest lakes in Pakistan. Completely snowbound."),
            W(9,2,-14,"Coldest — inaccessible",                  false,false,false,true,false,"Solitary",false,1,"Inaccessible."),
            W(9,3, -7,"Still frozen",                            false,false,false,true,false,"Solitary",false,1,"Road still blocked."),
            W(9,4, -2,"Road opens late April, snow everywhere",  false,true ,false,true,false,"Low",     true, 3,"Snow-draped landscape. Road open but icy at night."),
            W(9,5,  3,"Cool, lake ice-free, spectacular",        true, true ,false,true,false,"Moderate",true,5,"Pristine lake with snow peaks. Cold but magnificent."),
            W(9,6,  8,"Peak season, clear and blue",             true, false,false,false,false,"Very High",true,5,"KKH passes Lulusar — very accessible. Stunning on clear days."),
            W(9,7,  9,"Monsoon clouds swirl in, beautiful haze", false,true ,true, false,false,"High",   true,3,"Dramatic monsoon clouds over the lake. Still accessible via N-15."),
            W(9,8,  8,"Cloudy with showers",                     false,true ,true, false,false,"Moderate",true,3,"Quieter. Cool and fresh."),
            W(9,9,  5,"Post-monsoon perfection",                 true, false,false,false,false,"Low",    true,5,"Crystal clear. Almost no visitors. Perfect reflections."),
            W(9,10, 0,"Very cold, closing by end of month",      true, false,false,true, false,"Solitary",true,2,"Last access window. Snow possible any day."),
            W(9,11,-5,"Road closed",                             false,false,false,true, false,"Solitary",false,1,"Inaccessible."),
            W(9,12,-9,"Deep winter",                             false,false,false,true, false,"Solitary",false,1,"Inaccessible."),
        });

        // ══════════════════════════════════════════════════════════════════
        // 10 – SHOGRAN (KPK, Kaghan, ~2362 m)
        // ══════════════════════════════════════════════════════════════════
        list.AddRange(new[]
        {
            W(10,1, -4,"Snow-covered meadows, road closed",      false,false,false,true,false,"Solitary",false,1,"Road from Balakot to Shogran closed. Only for the very adventurous on foot."),
            W(10,2, -4,"Continued snow",                         false,false,false,true,false,"Solitary",false,1,"Closed."),
            W(10,3,  2,"Melting snow, mud season",               false,true ,false,true,false,"Solitary",true, 2,"Road opens cautiously. Muddy. Resorts not yet open."),
            W(10,4,  8,"Spring arrives, meadows turning green",  false,true ,true, true, true,"Low",     true, 3,"Cool and fresh. Meadows turning green. Some resorts opening."),
            W(10,5, 14,"Lovely spring, Siri Lake accessible",    true, true ,true, false,true,"Moderate",true, 4,"Pine forest in full foliage. Comfortable temperatures."),
            W(10,6, 18,"Peak season, very popular",              true, false,false,false,false,"Very High",true,4,"Great weather. Very busy with families. Book well in advance."),
            W(10,7, 18,"Monsoon rains, cloudy and cool",         false,true ,true, false,true,"High",    true, 2,"Rain makes the meadow green but paths muddy. Risk of landslides on access road."),
            W(10,8, 17,"Monsoon continues",                      false,true ,true, false,true,"Moderate",true, 2,"Still rainy. Fewer visitors. Atmospheric forest experience."),
            W(10,9, 13,"Post-monsoon, exceptional views",        true, false,false,false,false,"High",   true, 5,"Nanga Parbat visible on clear days. Green meadows, crisp air. Ideal."),
            W(10,10, 8,"Autumn gold, stunning meadows",          true, false,false,false,false,"Moderate",true,5,"Autumn foliage in the pine and deciduous forests. One of the best times."),
            W(10,11, 2,"Cold, road closing",                     false,true ,false,true, false,"Low",    true, 2,"Resorts closing. Cold but peaceful."),
            W(10,12,-3,"Winter, road closed",                    false,false,false,true, false,"Solitary",false,1,"Road closed. No access."),
        });

        // ══════════════════════════════════════════════════════════════════
        // 11 – FAIRY MEADOWS (Gilgit-Baltistan, ~3300 m)
        // ══════════════════════════════════════════════════════════════════
        list.AddRange(new[]
        {
            W(11,1,-15,"Extreme winter, completely buried",       false,false,false,true,false,"Solitary",false,1,"Fairy Meadows under 4+ metres of snow. Jeep track completely impassable."),
            W(11,2,-16,"Coldest month, inaccessible",            false,false,false,true,false,"Solitary",false,1,"Inaccessible."),
            W(11,3, -8,"Still deep snow",                        false,false,false,true,false,"Solitary",false,1,"Track still closed."),
            W(11,4, -1,"Jeep track opens late April",            false,true ,false,true,false,"Low",     true, 3,"Snow melting fast. Track open but muddy. Nanga Parbat views stunning."),
            W(11,5,  6,"Cold mornings, warm afternoons",         true, false,false,true,false,"Moderate",true, 4,"Meadow green, wildflowers blooming. Nanga Parbat perfectly clear."),
            W(11,6, 11,"Warm, clear — Nanga Parbat spectacular", true, false,false,false,false,"High",   true, 5,"Peak season. Sunny and warm. Base camp visible. Book huts in advance."),
            W(11,7, 12,"Sunny — GB dry, no monsoon here",        true, false,false,false,false,"High",   true, 5,"Unlike KPK, GB doesn't get monsoon. Warm, clear, perfect. Equally stunning."),
            W(11,8, 11,"Still sunny and warm",                   true, false,false,false,false,"Moderate",true,5,"August is excellent. Slightly quieter than July. Best Nanga Parbat views."),
            W(11,9,  7,"Cooling down, crystal clear",            true, false,false,false,false,"Low",    true,4,"Very clear. Cooler nights. Fewer visitors. Good photography conditions."),
            W(11,10, 0,"Cold, track closing by end of month",    true, false,false,true, false,"Solitary",true,2,"Very cold at night. Track closes mid-October. Last access window."),
            W(11,11,-8,"Track closed, winter approaching",       false,false,false,true, false,"Solitary",false,1,"Inaccessible."),
            W(11,12,-13,"Deep winter",                           false,false,false,true, false,"Solitary",false,1,"Inaccessible."),
        });

        // ══════════════════════════════════════════════════════════════════
        // 12 – NALTAR VALLEY (Gilgit-Baltistan, ~2898 m)
        // ══════════════════════════════════════════════════════════════════
        list.AddRange(new[]
        {
            W(12,1,-10,"Ski season, deep snow, popular with skiers",true,false,false,true,false,"Moderate",true,3,"Pakistan's premier ski resort. Naltar road maintained for skiers. Cold but fun."),
            W(12,2,-10,"Peak ski season",                         true,false,false,true,false,"Moderate",true,4,"Best ski conditions. Powder snow. Sunny GB skies. Great for winter sports."),
            W(12,3, -4,"Ski season ending, spring approaching",   true,false,false,true,false,"Low",     true, 3,"Last ski weeks. Snow melting rapidly lower down."),
            W(12,4,  3,"Spring melt, wildflowers begin",          true,false,false,true,false,"Low",     true, 3,"Beautiful transition. Green grass appearing under receding snow."),
            W(12,5, 10,"Lovely spring, colourful wildflowers",    true,false,false,false,false,"Moderate",true,5,"Naltar's famous multi-coloured wildflower fields at their best."),
            W(12,6, 14,"Warm and sunny, turquoise lakes",         true,false,false,false,false,"High",   true, 5,"Peak season. Three iconic turquoise Naltar lakes. Stunning."),
            W(12,7, 15,"Sunny and warm — GB unaffected by monsoon",true,false,false,false,false,"High",  true, 5,"GB stays dry while KPK gets monsoon. Ideal conditions. Very popular."),
            W(12,8, 14,"Excellent summer continues",              true,false,false,false,false,"Moderate",true,5,"August equally beautiful. Slightly quieter. Lakes brilliant blue."),
            W(12,9,  9,"Autumn, colours changing",                true,false,false,false,false,"Low",    true, 4,"Pine forest turns gold. Very quiet. Serene atmosphere."),
            W(12,10, 2,"Cold autumn, first snow approaching",     true,false,false,true, false,"Solitary",true,3,"Cold nights. Early snowfall possible. Dramatic autumn scenery."),
            W(12,11,-5,"Winter arrives, ski prep underway",       false,false,false,true, false,"Low",   true, 2,"Resort preparing for ski season. Limited access."),
            W(12,12,-9,"Ski season starting",                     true,false,false,true, false,"Low",    true,3,"Ski resort open. Early ski season."),
        });

        // ══════════════════════════════════════════════════════════════════
        // 13 – HUNZA VALLEY (Gilgit-Baltistan, ~2438 m)
        // ══════════════════════════════════════════════════════════════════
        list.AddRange(new[]
        {
            W(13,1, -2,"Cold but sunny, KKH open",               true, false,false,true,false,"Low",     true, 3,"Hunza accessible year-round via KKH. Cold but clear. Few tourists."),
            W(13,2, -1,"Cold, famous blossom season approaching", true, false,false,true,false,"Low",     true, 3,"Anticipation builds for cherry blossoms. Very cold nights."),
            W(13,3,  7,"Cherry blossom explosion — peak season!", true, false,false,false,false,"Very High",true,5,"Hunza's most famous season. Pink and white cherry blossoms against Rakaposhi. Iconic."),
            W(13,4, 13,"Post-blossom, lush and green",           true, false,false,false,false,"High",   true, 4,"Still beautiful. Apricot trees leafing. Warm afternoons."),
            W(13,5, 18,"Warm and pleasant, apricots ripening",   true, false,false,false,false,"High",   true, 4,"Excellent weather. Valley very green. Eagle's Nest views superb."),
            W(13,6, 22,"Hot in valley, cool at altitude",        true, false,false,false,false,"Very High",true,4,"Peak summer tourism. Very hot at valley floor. Cool at Baltit/Altit."),
            W(13,7, 23,"Sunny and warm — GB misses the monsoon", true, false,false,false,false,"Very High",true,5,"GB remains dry. July is outstanding. Rakaposhi, Ultar, Ladyfinger all clear."),
            W(13,8, 22,"Hot and sunny, apricot harvest",         true, false,false,false,false,"High",   true,5,"Golden apricots everywhere. Very sunny. Excellent for photography and culture."),
            W(13,9, 17,"Golden autumn, apple harvest",           true, false,false,false,false,"Moderate",true,5,"Crimson foliage against snow peaks. Apple and walnut harvest. Stunning."),
            W(13,10,11,"Cool autumn, fewer crowds",              true, false,false,false,false,"Moderate",true,4,"Beautiful colours. Very comfortable temperatures. Highly recommended."),
            W(13,11, 4,"Cold, tourist season ending",            true, false,false,true, false,"Low",    true, 2,"KKH open but cold. Hotels reducing services."),
            W(13,12,-1,"Cold winter, KKH open",                  true, false,false,true, false,"Low",    true, 2,"Very cold. Few tourists. Local life continues."),
        });

        // ══════════════════════════════════════════════════════════════════
        // 14 – NEELUM VALLEY (Azad Kashmir, ~1500–2800 m)
        // ══════════════════════════════════════════════════════════════════
        list.AddRange(new[]
        {
            W(14,1, -1,"Cold and snowy in upper valley",         false,true ,false,true,false,"Low",     true, 2,"Lower valley (Kutton/Keran) accessible. Upper Neelum (Sharda/Kel) road risky."),
            W(14,2,  0,"Cold, some snow on upper road",          false,true ,false,true,false,"Low",     true, 2,"Limited access. Kutton Waterfall lovely with snow backdrop."),
            W(14,3,  7,"Spring greenery begins",                 false,true ,true, false,true,"Low",     true, 3,"Road condition improving. Fresh green hills. AJK border formalities required."),
            W(14,4, 12,"Lush spring, waterfalls at peak",        false,true ,true, false,true,"Moderate",true, 4,"Beautiful. Neelum river swollen with snowmelt. Very green."),
            W(14,5, 16,"Pre-monsoon, wonderful conditions",      true, true ,false,false,false,"Moderate",true,5,"Best pre-monsoon time. Clear skies, green hills, flowing river."),
            W(14,6, 20,"Early monsoon signals, still pleasant",  true, true ,true, false,true,"High",    true, 4,"Beautiful but early monsoon showers. Very popular with AJK tourists."),
            W(14,7, 20,"Heavy monsoon, lush but dangerous",      false,true ,true, false,true,"Moderate",true,2,"Heavy monsoon rains. Landslides frequent on Neelum Road. Major flood risk."),
            W(14,8, 19,"Monsoon continues, rivers flood",        false,true ,true, false,true,"Low",     true, 2,"Dangerous road conditions. Travel advisories often issued."),
            W(14,9, 15,"Post-monsoon golden period",             true, false,false,false,false,"High",   true, 5,"Best month for Neelum. Roads clear, valley green, weather perfect."),
            W(14,10,10,"Autumn clarity, stunning valley",        true, false,false,false,false,"High",   true, 5,"Superb. Deciduous forests turn golden. River calmer. Perfect conditions."),
            W(14,11, 4,"Autumn fading, upper road closing",      false,true ,false,true, false,"Moderate",true,3,"Still pleasant in lower valley. Upper Neelum closing."),
            W(14,12, 0,"Cold, limited upper access",             false,false,false,true, false,"Low",    true, 2,"Lower valley accessible. Upper valley snowed in."),
        });

        // ══════════════════════════════════════════════════════════════════
        // 15 – RATTI GALI LAKE (Azad Kashmir, ~3700 m)
        // ══════════════════════════════════════════════════════════════════
        list.AddRange(new[]
        {
            W(15,1,-14,"Completely frozen, inaccessible",        false,false,false,true,false,"Solitary",false,1,"One of AJK's most remote alpine lakes. Buried under deep snow."),
            W(15,2,-15,"Deepest winter",                         false,false,false,true,false,"Solitary",false,1,"Inaccessible."),
            W(15,3, -7,"Still snow-covered",                     false,false,false,true,false,"Solitary",false,1,"Road from Dowarian still closed."),
            W(15,4, -2,"Road opens late April, snow fields",     false,true ,false,true,false,"Low",     true, 3,"Trek possible from Dowarian but snow-shoes needed. Dramatic scenery."),
            W(15,5,  4,"Lake ice-free, wildflowers carpet",      true, true ,false,true,false,"Moderate",true, 5,"Spectacular wildflower bloom around the lake. Snow peaks reflected in water."),
            W(15,6,  9,"Peak season, clear and sunny",           true, false,false,false,false,"High",   true, 5,"Undoubtedly the best month. Turquoise lake, green hills, clear sky."),
            W(15,7, 10,"Monsoon hits AJK, rain and cloud",       false,true ,true, false,false,"Moderate",true,2,"Heavy monsoon rain. Trail to lake slippery and treacherous."),
            W(15,8,  9,"Monsoon continues, misty and cold",      false,true ,true, false,false,"Low",    true, 2,"Atmospheric but risky. Trail often washed out."),
            W(15,9,  6,"Post-monsoon, crystal clarity",          true, false,false,false,false,"Low",    true,5,"Exceptional. Perfect lake reflections. Almost no visitors. Best photography."),
            W(15,10, 1,"Very cold, track closing",               true, false,false,true, false,"Solitary",true,2,"Closing for winter. Very cold nights. Last access window."),
            W(15,11,-6,"Inaccessible",                           false,false,false,true, false,"Solitary",false,1,"Road closed."),
            W(15,12,-11,"Deep winter",                           false,false,false,true, false,"Solitary",false,1,"Inaccessible."),
        });

        // ══════════════════════════════════════════════════════════════════
        // 16 – SHOUNTER LAKE (Azad Kashmir, ~3506 m)
        // ══════════════════════════════════════════════════════════════════
        list.AddRange(new[]
        {
            W(16,1,-12,"Deep winter, inaccessible",              false,false,false,true,false,"Solitary",false,1,"Remote lake with very rough access. Buried in winter."),
            W(16,2,-13,"Completely closed",                      false,false,false,true,false,"Solitary",false,1,"Inaccessible."),
            W(16,3, -5,"Still snowbound",                        false,false,false,true,false,"Solitary",false,1,"Jeep track from Kel still blocked."),
            W(16,4,  0,"Track slowly clearing",                  false,true ,false,true,false,"Solitary",true, 2,"4x4 may reach base but trail still icy."),
            W(16,5,  6,"Cool spring, beautiful lake",            true, true ,false,true,false,"Low",     true, 4,"Serene and peaceful. Very few visitors. Lake ice-free."),
            W(16,6, 10,"Best weather, stunning scenery",         true, false,false,false,false,"Low",    true, 5,"Undiscovered gem. Perfect conditions. Crystal-clear lake surrounded by peaks."),
            W(16,7, 11,"Monsoon brings rain, trail risky",       false,true ,true, false,false,"Solitary",true,2,"Monsoon rain in AJK. Steep trail becomes slippery."),
            W(16,8, 10,"Monsoon continues",                      false,true ,true, false,false,"Solitary",true,2,"Only for experienced trekkers with guide."),
            W(16,9,  7,"Post-monsoon clarity, magnificent",      true, false,false,false,false,"Solitary",true,5,"One of the most remote and beautiful lakes in Pakistan. Perfect in September."),
            W(16,10, 2,"Cold, track closing",                    true, false,false,true, false,"Solitary",true,2,"Very cold. Last access window. Track closing."),
            W(16,11,-5,"Closed for winter",                      false,false,false,true, false,"Solitary",false,1,"Inaccessible."),
            W(16,12,-9,"Deep winter",                            false,false,false,true, false,"Solitary",false,1,"Inaccessible."),
        });

        // ══════════════════════════════════════════════════════════════════
        // 17 – KUMRAT VALLEY (KPK, Dir, ~2150 m)
        // ══════════════════════════════════════════════════════════════════
        list.AddRange(new[]
        {
            W(17,1, -3,"Deep snow, road closed from Thal",       false,false,false,true,false,"Solitary",false,1,"Kumrat road to Jahaz Banda closed. Valley inaccessible."),
            W(17,2, -3,"Continued winter closure",               false,false,false,true,false,"Solitary",false,1,"Inaccessible."),
            W(17,3,  4,"Snow melting, road beginning to open",   false,true ,false,true,false,"Solitary",true, 2,"Track opens cautiously. Muddy and rough."),
            W(17,4,  9,"Spring bloom, wildflowers appearing",    false,true ,true, false,true,"Low",     true, 3,"Beautiful spring. Lower valley accessible. Deodar cedars leafing."),
            W(17,5, 15,"Gorgeous spring, best wildflowers",      true, true ,true, false,true,"Moderate",true, 4,"Peak wildflower season. Very green. Clear river. Delightful."),
            W(17,6, 19,"Warm summer, popular with visitors",     true, true ,false,false,false,"High",   true, 4,"Great weather. Dense cedar forest provides shade. Busy but beautiful."),
            W(17,7, 19,"Monsoon hits Dir, heavy rain",           false,true ,true, false,true,"Moderate",true,2,"Monsoon rains bring flooding risk. Panjkora River swells. Road risks."),
            W(17,8, 18,"Monsoon continues, lush green",          false,true ,true, false,true,"Low",     true, 2,"Very green but precarious. Check road conditions before travelling."),
            W(17,9, 14,"Post-monsoon clarity, outstanding",      true, false,false,false,false,"Moderate",true,5,"Best conditions. Cedar forest golden-green, clear river, perfect weather."),
            W(17,10, 9,"Autumn colours, quiet valley",           true, false,false,false,false,"Low",    true, 4,"Autumn foliage beautiful. Very quiet. Ideal for peaceful retreat."),
            W(17,11, 3,"Road closing for winter",                false,true ,false,true, false,"Solitary",true,1,"Road closes mid-November. Very cold."),
            W(17,12,-2,"Winter, inaccessible",                   false,false,false,true, false,"Solitary",false,1,"Closed for winter."),
        });

        // ══════════════════════════════════════════════════════════════════
        // 18 – KERAN (Azad Kashmir, ~1400 m)
        // ══════════════════════════════════════════════════════════════════
        list.AddRange(new[]
        {
            W(18,1,  2,"Cold, lower Neelum road open",           false,true ,false,true,false,"Low",     true, 2,"Keran is in lower Neelum valley. Accessible but cold."),
            W(18,2,  3,"Cool, quiet off-season",                 false,true ,false,true,false,"Low",     true, 2,"Quiet. River low and calm."),
            W(18,3,  9,"Spring arriving, river fresh",           false,true ,true, false,true,"Low",     true, 3,"Green hills, gentle river. Pleasant early season visit."),
            W(18,4, 14,"Warm spring, lush green",                true, true ,true, false,true,"Moderate",true, 4,"Beautiful riverside location. Neelum River crystal clear."),
            W(18,5, 18,"Ideal pre-monsoon, peaceful",            true, false,false,false,false,"Moderate",true,5,"Perfect weather. Lush hillsides. Very relaxing riverside camping."),
            W(18,6, 22,"Warm, popular with AJK visitors",        true, true ,true, false,true,"High",    true, 4,"Great weather. Gets busy with domestic tourists."),
            W(18,7, 21,"Heavy monsoon rain, flood risk",         false,true ,true, false,true,"Moderate",true,2,"Neelum River can flood. Travel with caution."),
            W(18,8, 20,"Monsoon continues",                      false,true ,true, false,true,"Low",     true, 2,"Risky river crossing if any. Wet and humid."),
            W(18,9, 16,"Post-monsoon perfection",                true, false,false,false,false,"High",   true,5,"Excellent. Green hills, clear river, great weather. Very popular in September."),
            W(18,10,11,"Autumn gold, lovely views",              true, false,false,false,false,"Moderate",true,4,"Beautiful foliage. Quieter than Sep. Highly recommended."),
            W(18,11, 5,"Autumn fading, cool",                    false,true ,false,false,false,"Low",    true, 3,"Still accessible. Peaceful."),
            W(18,12, 3,"Cold winter, quiet",                     false,false,false,true, false,"Low",    true, 2,"Accessible but cold. Not a destination month."),
        });

        // ══════════════════════════════════════════════════════════════════
        // 19 – ATTABAD LAKE (Gilgit-Baltistan, ~2638 m)
        // ══════════════════════════════════════════════════════════════════
        list.AddRange(new[]
        {
            W(19,1,  0,"Cold but KKH open, lake beautiful",      true, false,false,true,false,"Low",     true, 3,"Attabad is accessible year-round via KKH tunnels. Turquoise lake stunning in snow."),
            W(19,2,  1,"Cold but sunny, few visitors",           true, false,false,true,false,"Low",     true, 3,"Very clear. Snow-capped peaks reflected in lake. Serene."),
            W(19,3,  6,"Warming up, spring approaching",         true, false,false,true,false,"Low",     true, 3,"Lake brilliant turquoise as ice fully melts. Cherry blossoms in Hunza above."),
            W(19,4, 12,"Warm spring, boat rides start",          true, false,false,false,false,"Moderate",true,4,"Boat services resume. Lake at its most beautiful with surrounding green hills."),
            W(19,5, 17,"Warm and sunny, very popular",           true, false,false,false,false,"High",   true, 5,"Peak beauty. Brilliant turquoise contrasting with brown cliffs. Very busy."),
            W(19,6, 21,"Hot valley, lake stunning",              true, false,false,false,false,"Very High",true,4,"Very hot at lake level. Early morning visits best. Crowds high."),
            W(19,7, 22,"GB stays dry — hot and sunny",           true, false,false,false,false,"Very High",true,5,"GB's dry season. Lake colour at its deepest turquoise. Extremely popular."),
            W(19,8, 21,"Excellent summer conditions",            true, false,false,false,false,"High",   true,5,"Superb conditions. Heat manageable with lake breeze. Beautiful colour."),
            W(19,9, 16,"Autumn, cooler and clearer",             true, false,false,false,false,"Moderate",true,5,"Ideal visiting conditions. Quieter than July/August. Superb photography."),
            W(19,10,10,"Cool autumn, lake serene",               true, false,false,false,false,"Moderate",true,4,"Quiet and beautiful. Snow dusting on surrounding peaks."),
            W(19,11, 3,"Cold, very few tourists",                true, false,false,true, false,"Low",    true, 2,"KKH open. Cold but lake still turquoise. Off-season gem."),
            W(19,12, 0,"Cold winter, KKH open",                  true, false,false,true, false,"Low",    true, 2,"Accessible but cold. Very quiet."),
        });

        return list;
    }
}
