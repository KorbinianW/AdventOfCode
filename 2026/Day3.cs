namespace AoC2026
{
    public class Day3
    {
        public int Part1()
        {
            string[] input = File.ReadLines("day3.txt").ToArray();

            int count = 0;

            for (int i = 0; i < input.Length; i++)
            {
                string line = input[i];
                for (int l = 0; l < line.Length; l++)
                {
                    if (line[l] == '#')
                    {
                        for (int j = i + 1; j < input.Length; j++)
                        {
                            if (input[j][l] == '#')
                            {
                                int dots = j - i - 1;

                                if (l + dots + 1 < line.Length && j < input.Length)
                                {
                                    if (input[i][l + dots + 1] == '#' && input[j][l + dots + 1] == '#')
                                    {
                                        count++;
                                    }
                                }
                            }
                        }
                    }
                }
            }

            return count;
        }

        public int Part2()
        {
            string[] input = File.ReadLines("day3.txt").ToArray();

            int count = 0;

            for (int i = 0; i < input.Length; i++)
            {
                for (int l = 0; l < input[i].Length; l++)
                {
                    if (input[i][l] == '#')
                    {
                        for (int j = i + 1; j < input.Length; j++)
                        {
                            for (int k = 0; k < input[i].Length; k++)
                            {
                                if (input[j][k] == '#')
                                {
                                    if (k < l)
                                    {
                                        int dotsLeft = l - k;
                                        int dotsDown = j - i;

                                        if (j + dotsLeft < input.Length && k + dotsDown < input[j].Length
                                            && i + dotsLeft < input.Length && l + dotsDown < input[i].Length)
                                        {
                                            bool bottomHashtag = input[j + dotsLeft][k + dotsDown] == '#';
                                            bool rightHashtag = input[i + dotsLeft][l + dotsDown] == '#';
                                            if (bottomHashtag && rightHashtag)
                                            {
                                                count++;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return Part1() + count;
        }
    }
}
