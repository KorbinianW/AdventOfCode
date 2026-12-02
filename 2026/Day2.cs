namespace AoC2026
{
    public class Day2
    {
        public int Part1()
        {
            char[] instructions = File.ReadAllText("day2.txt").ToCharArray();
            string waypoint = "roygbv";

            int currentIndex = 0;
            int distance = 0;

            foreach (char instruction in instructions)
            {
                int index = waypoint.IndexOf(instruction);
                if (index > currentIndex)
                {
                    distance += index - currentIndex;
                    currentIndex = index;
                }
                else if (index < currentIndex)
                {
                    distance += waypoint.Length - currentIndex + index;
                    currentIndex = index;
                }
                else if (index == currentIndex)
                {
                    distance += 6;
                }
            }

            return distance;
        }

        public int Part2()
        {
            char[] instructions = File.ReadAllText("day2.txt").ToCharArray();
            List<char> rearrangedInstructions = new();

            rearrangedInstructions.AddRange(instructions.Where(x => x == 'r'));
            rearrangedInstructions.AddRange(instructions.Where(x => x == 'v'));
            rearrangedInstructions.AddRange(instructions.Where(x => x == 'b'));
            rearrangedInstructions.AddRange(instructions.Where(x => x == 'g'));
            rearrangedInstructions.AddRange(instructions.Where(x => x == 'y'));
            rearrangedInstructions.AddRange(instructions.Where(x => x == 'o'));

            string waypoint = "roygbv";

            int currentIndex = 0;
            int distance = 0;

            foreach (char instruction in rearrangedInstructions)
            {
                int index = waypoint.IndexOf(instruction);
                if (index > currentIndex)
                {
                    distance += index - currentIndex;
                    currentIndex = index;
                }
                else if (index < currentIndex)
                {
                    distance += waypoint.Length - currentIndex + index;
                    currentIndex = index;
                }
                else if (index == currentIndex)
                {
                    distance += 6;
                }
            }

            return distance;
        }
    }
}
