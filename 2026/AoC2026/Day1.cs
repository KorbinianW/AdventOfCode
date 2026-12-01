namespace AoC2026
{
    public class Day1
    {
        public int Part1()
        {
            List<string> input = File.ReadAllLines(@"C:\Dev\AdventOfCode\2026\AoC2026\input\day1.txt").ToList();

            var orderedItems = input.GroupBy(x => x)
                .Select(g => new { Value = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .ToList();

            int first = int.Parse(orderedItems[0].Value);
            int second = int.Parse(orderedItems[1].Value);
            int third = int.Parse(orderedItems[2].Value);

            return first * second * third;
        }

        public int Part2()
        {
            List<string> input = File.ReadAllLines(@"C:\Dev\AdventOfCode\2026\AoC2026\input\day1.txt").ToList();
            var orderedItems = input.GroupBy(x => x)
                .Select(g => new { Value = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .ToList();

            int first = int.Parse(orderedItems[orderedItems.Count - 1].Value);
            int second = int.Parse(orderedItems[orderedItems.Count - 2].Value);
            int third = int.Parse(orderedItems[orderedItems.Count - 3].Value);

            return first * second * third;
        }
    }
}
