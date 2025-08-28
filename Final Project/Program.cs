namespace MusicMatcher
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {

                Console.WriteLine("Type your request (e.g. 'person likes classical music and jazz' \n 'student seeks focus music' \n 'teenager listens to energetic pop and jazz'):");
                string? input = Console.ReadLine();

                // Crazy input check comes first
                if (IsCrazyInput(input))
                {
                    Console.WriteLine("Crazy input!");
                    return; // exit before loading dataset
                }

                // Load classifiers
                var nb = new NaiveBayesClassifier();
                var knn = new KNNMusic("dataset_now.csv");  //dataset_now.csv

                // Step 1: Mood detection
                string mood = nb.Predict(input);
                double[] moodVector = GetMoodVector(mood);
                Console.WriteLine($"\nDetected Mood: {mood}");

                // Step 2: Genre extraction (multi-genre, but use only the first)
                var genres = ExtractGenres(input);
                string mainGenre = "";   // declare here

                if (genres.Count > 0)
                {
                    Console.WriteLine("Detected Genres: " + string.Join(", ", genres));
                    mainGenre = genres[0]; // assign inside
                    Console.WriteLine("Using main genre: " + mainGenre);
                }
                else
                {
                    Console.WriteLine("No clear genre detected, using all genres.");
                }

                // Step 3: Recommendations
                var recs = knn.Recommend(moodVector, new List<string> { mainGenre }, 5);


                if (recs.Count == 0)
                    Console.WriteLine("\nNo recommendations found.");
                else
                {
                    Console.WriteLine("\nRecommended Songs:");
                    foreach (var rec in recs)
                        Console.WriteLine("- " + rec);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Fatal Error] {ex.Message}");
            }
        }


        private static bool IsCrazyInput(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return true;

            bool allDigits = true;
            foreach (char ch in input)
            {
                if (!char.IsDigit(ch))
                {
                    allDigits = false;
                    break;
                }
            }
            if (allDigits) return true;

            bool allSymbols = true;
            foreach (char ch in input)
            {
                if (!char.IsPunctuation(ch) && !char.IsSymbol(ch))
                {
                    allSymbols = false;
                    break;
                }
            }
            if (allSymbols) return true;

            return false;
        }

        private static List<string> ExtractGenres(string input)
        {
            string[] genres = {
    "acoustic", "afrobeat", "alt rock", "alternative", "ambient",
    "anime", "black metal", "bluegrass", "blues", "brazil",
    "breakbeat", "british", "cantopop", "chicago house", "children",
    "chill", "classical", "club", "comedy", "country", "dance",
    "dancehall", "death metal", "deep house", "detroit techno",
    "disco", "disney", "drum and bass", "dub", "dubstep", "edm",
    "electro", "electronic", "emo", "folk", "forro", "french", "funk",
    "garage", "german", "gospel", "goth", "grindcore", "groove",
    "grunge", "guitar", "happy", "hard rock", "hardcore", "hardstyle",
    "heavy metal", "hip hop", "honky tonk", "house", "idm", "indian",
    "indie pop", "indie", "industrial", "iranian", "j dance", "j idol",
    "j pop", "j rock", "jazz", "k pop", "kids", "latin", "latino",
    "malay", "mandopop", "metal", "metalcore", "minimal techno", "mpb",
    "new age", "opera", "pagode", "party", "piano", "pop film", "pop",
    "power pop", "progressive house", "psych rock", "punk rock",
    "punk", "r n b", "reggae", "reggaeton", "rock n roll", "rock",
    "rockabilly", "romance", "sad", "salsa", "samba", "sertanejo",
    "show tunes", "singer songwriter", "ska", "sleep", "songwriter",
    "soul", "spanish", "study", "swedish", "synth pop", "tango",
    "techno", "trance", "trip hop", "turkish", "world music"
};


            List<string> found = new List<string>();  //selects only 1 genre

            foreach (var g in genres)
            {
                if (input.ToLower().Contains(g))
                    found.Add(g);
            }

            return found;
        }

        private static double[] GetMoodVector(string mood)
        {
            if (mood == "energetic")
                return new double[] { 130, 0.8, 0.9, 0.8 };
            else if (mood == "romantic")
                return new double[] { 80, 0.6, 0.4, 0.3 };
            else if (mood == "sad")
                return new double[] { 60, 0.2, 0.2, 0.1 };
            else if (mood == "focus")
                return new double[] { 70, 0.4, 0.3, 0.2 };
            else if (mood == "calm")
                return new double[] { 65, 0.3, 0.2, 0.2 };
            else if (mood == "wild")
                return new double[] { 150, 0.7, 1.0, 0.9 };
            else // neutral fallback
                return new double[] { 100, 0.5, 0.5, 0.5 };
        }
    }
}
