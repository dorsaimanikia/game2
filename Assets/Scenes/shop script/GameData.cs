public static class GameData
{
    public static int lastScore = 0;
    public static int extraHearts = 0;
    public static string lastLevel = "";

    // 🔹 تابع ریست کامل
    public static void ResetAll()
    {
        lastScore = 0;
        extraHearts = 0;
        lastLevel = "";
    }
}
