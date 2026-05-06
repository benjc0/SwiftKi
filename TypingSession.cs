public class TypingSession
{
    private string textToType;
    private int currentIndex;
    private int errorCount = 0;

    public string TextToType => textToType;
    public int CurrentIndex => currentIndex;
    public int ErrorCount => errorCount;
    public bool IsComplete => currentIndex >= textToType.Length;

    public TypingSession()
    {
        textToType = TextProvider.GetRandomText();
        currentIndex = 0;
    }

    public void Session()
    {
        Console.WriteLine("Type the following text:");
        Console.WriteLine(textToType);
        Console.WriteLine(new string('-', textToType.Length));

        bool isStarted = false;        
        
        while (!IsComplete)
        {
            char inputChar = Console.ReadKey(true).KeyChar;
            if (!isStarted)
            {
                TimerService.StartTimer();
                isStarted = true;
            }

            if (inputChar == textToType[currentIndex])
            {
                Console.Write(inputChar);
                currentIndex++;
                if (IsComplete)
                {
                    TimerService.StopTimer();
                    Console.WriteLine("\n\nCongratulations! You've completed the typing session.");
                    Console.WriteLine($"Errors: {errorCount}");
                    Console.WriteLine("WPM: " + Math.Round(TimerService.CalculateWPM(textToType.Length, errorCount), 0));
                }

            } else
            {
                Console.Write("");
                errorCount++;
            }
        }
    }

}