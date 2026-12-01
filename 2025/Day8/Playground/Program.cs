namespace Playground
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] input = File.ReadAllLines("C:\\Dev\\AdventOfCode\\2025\\Day8\\Playground\\input.txt");
            int[][] coordinates = new int[input.Length][];

            for (int i = 0; i < input.Length; i++)
            {

                string[] stringPoint = input[i].Split(',');
                int[] point = new int[3];

                for (int j = 0; j < 3; j++)
                {
                    point[j] = int.Parse(stringPoint[j]);
                }

                coordinates[i] = point;
            }


        }
    }
}
