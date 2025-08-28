using System;
using System.Collections.Generic;
using System.IO;

namespace MusicMatcher
{
    internal class KNNMusic
    {
        private List<(double[] features, string song, string artist, string genre)> dataset;

        public KNNMusic(string filename)
        {
            dataset = new List<(double[], string, string, string)>();
            LoadDataset(filename);

            if (dataset.Count == 0)
                throw new Exception("Dataset is empty. Cannot recommend songs.");
        }

        private void LoadDataset(string filename)
        {
            if (!File.Exists(filename))
                throw new FileNotFoundException("Dataset file not found: " + filename);

            string[] lines = File.ReadAllLines(filename);

            for (int i = 1; i < lines.Length; i++) // skip header
            {
                string line = lines[i];
                string[] parts = line.Split(',');

                if (parts.Length < 7)
                {
                    Console.WriteLine("Skipped invalid row: " + line);
                    continue;
                }

                string song = parts[0].Trim();
                string artist = parts[1].Trim();
                string genre = parts[2].Trim();

                bool ok1 = double.TryParse(parts[3], out double tempo);
                bool ok2 = double.TryParse(parts[4], out double valence);
                bool ok3 = double.TryParse(parts[5], out double energy);
                bool ok4 = double.TryParse(parts[6], out double danceability);

                if (ok1 && ok2 && ok3 && ok4)
                {
                    dataset.Add((new double[] { tempo, valence, energy, danceability }, song, artist, genre));
                }
                else
                {
                    Console.WriteLine("Skipped invalid numeric row: " + line);
                }
            }
        }

        private double Distance(double[] a, double[] b)
        {
            double sum = 0;
            for (int i = 0; i < a.Length; i++)
            {
                double diff = a[i] - b[i];
                sum += diff * diff;
            }
            return Math.Sqrt(sum);
        }

        public List<string> Recommend(double[] inputFeatures, List<string> genres, int k)
        {
            List<(string songInfo, double dist)> distances = new List<(string, double)>();

            foreach (var item in dataset)
            {
                // check genre filter
                if (genres.Count > 0 && !genres.Contains(item.genre.ToLower()))
                    continue;

                double d = Distance(inputFeatures, item.features);
                string info = $"{item.song} by {item.artist} ({item.genre})";
                distances.Add((info, d));
            }

            distances.Sort((a, b) => a.dist.CompareTo(b.dist));

            List<string> recommendations = new List<string>();
            for (int i = 0; i < Math.Min(k, distances.Count); i++)
                recommendations.Add(distances[i].songInfo);

            return recommendations;
        }
    }
}
