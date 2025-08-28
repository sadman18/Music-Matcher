using System;
using System.Collections.Generic;
using System.Linq;

namespace MusicMatcher
{
    internal class NaiveBayesClassifier
    {
        private Dictionary<string, List<string>> trainingData;

        public NaiveBayesClassifier()
        {
            trainingData = new Dictionary<string, List<string>>
            {
                { "energetic", new List<string>{ "energetic","happy","dance","party","excited","uplifting","fast","active","gym" } },
                { "happy",     new List<string>{ "joy","cheerful","smile","fun","positive","bright","laugh" } },
                { "sad",       new List<string>{ "sad","cry","lonely","heartbroken","tears","depressed","slow" } },
                { "romantic",  new List<string>{ "love","romantic","kiss","relationship","heart","date","wedding" } },
                { "focus",     new List<string>{ "study","focus","concentration","work","productive","brain" } },
                { "calm",      new List<string>{ "relax","calm","peace","meditation","sleep","soothing" } },
                { "wild",      new List<string>{ "wild","crazy","festival","intense","extreme","loud" } }
            };
        }

        public string Predict(string input)
        {
            string[] words = input.ToLower().Split(new[] { ' ', ',', '.', '!' }, StringSplitOptions.RemoveEmptyEntries);

            Dictionary<string, int> scores = new Dictionary<string, int>();
            foreach (var mood in trainingData.Keys)
                scores[mood] = 0;

            foreach (var word in words)
            {
                foreach (var kv in trainingData)
                {
                    if (kv.Value.Contains(word))
                        scores[kv.Key]++;
                }
            }

            // Pick mood with highest score
            var best = scores.OrderByDescending(s => s.Value).First();
            return best.Value > 0 ? best.Key : "happy"; // default if nothing matches
        }
    }
}
