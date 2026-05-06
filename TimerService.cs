public class TimerService
{
    private static DateTime startTime;
    private static DateTime endTime;
    public int NetWPM = 0;

    public static void StartTimer() { startTime = DateTime.Now; }
    public static void StopTimer() { endTime = DateTime.Now; }
    public static double ElapsedTimeInSeconds() { return (endTime - startTime).TotalSeconds;}
    public static double CalculateWPM(int totalCharacters, int errorCount)
    {
        double minutes = ElapsedTimeInSeconds() / 60.0;
        double grossWPM = (totalCharacters / 5.0) / minutes;
        double netWPM = grossWPM - (errorCount / minutes);
        return Math.Max(0, netWPM);
    }
}