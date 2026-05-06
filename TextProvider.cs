public class TextProvider
{
    public static string  GetRandomText()
    {
        string[] texts = new []
        {
            "The quick brown fox jumps over the lazy dog while the sun sets behind the hills.",
            "In a galaxy far, far away, a young hero embarks on an epic adventure to save the universe from impending doom.",
            "Her laughter echoed through the empty halls, a haunting melody that sent shivers down the spine of anyone who heard it.",
            "The ancient ruins whispered secrets of a forgotten civilization, their crumbling walls holding the key to untold mysteries and hidden treasures."
        };

        Random random = new Random();

        int rng = random.Next(0, 4);
        return texts[rng];
    }

}