namespace Lesson1.Models
{
    public class Tuple
    {
        public int a { get; set; }
        public int b { get; set; }
        public int c { get; set; }
        public int d { get; set; }
        public int e { get; set; }

        public (int, int, int, int, int) Calculate(int a, int b, int c, int d, int e)
        {
            return (a, b, c, d, e);
        }
        public int FindMax(int a, int b, int c, int d, int e)
        {
            int max = Math.Max(a, Math.Max(b, Math.Max(c, Math.Max(d, e))));
            return max;
        }
        public int FindMin(int a, int b, int c, int d, int e)
        {
            int min = Math.Min(a, Math.Min(b, Math.Min(c, Math.Min(d, e))));
            return min;
        }
        public (int min , int max) Arr(int[] numbers)
        {
            int min = numbers.Min();  
            int max = numbers.Max();  

            return (min, max);
        }
    }
}
