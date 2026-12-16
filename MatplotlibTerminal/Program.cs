namespace MatplotlibTerminal
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var canvas = new Canvas(20, 10);



            //canvas.DrawLine(1, 2, 18, 5);
            canvas.DrawLine(2, 0, 4, 4);
            canvas.DrawLine(4, 4, 6, 6);
            canvas.DrawLine(6, 6, 8, 7);
            canvas.DrawLine(8, 7, 10, 8);
            canvas.DrawLine(10, 8, 12, 7);
            canvas.DrawLine(12, 7, 14, 6);
            canvas.DrawLine(14, 6, 16, 4);
            canvas.DrawLine(16, 4, 18, 0);

            canvas.Render();



        }
    }
}
