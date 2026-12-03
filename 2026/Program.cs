namespace AoC2026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Day1 day1 = new Day1();
            Console.WriteLine("Day 1 - Part 1: " + day1.Part1());
            Console.WriteLine("      - Part 2: " + day1.Part2());
            Console.WriteLine("--------------------------------");

            Day2 day2 = new Day2();
            Console.WriteLine("Day 2 - Part 1: " + day2.Part1());
            Console.WriteLine("      - Part 2: " + day2.Part2());
            Console.WriteLine("--------------------------------");

            Day3 day3 = new Day3();
            Console.WriteLine("Day 3 - Part 1: " + day3.Part1());
            Console.WriteLine("      - Part 2: " + day3.Part2());
            Console.WriteLine("--------------------------------");
        }
    }
}
