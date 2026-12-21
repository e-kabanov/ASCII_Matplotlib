namespace MatplotlibTerminal
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var canvas = new Canvas(40, 20);



            //canvas.DrawLine(1, 2, 18, 5);
            //canvas.DrawLine(2, 0, 4, 4);
            //canvas.DrawLine(4, 4, 6, 6);
            //canvas.DrawLine(6, 6, 8, 7);
            //canvas.DrawLine(8, 7, 10, 8);
            //canvas.DrawLine(10, 8, 12, 7);
            //canvas.DrawLine(12, 7, 14, 6);
            //canvas.DrawLine(14, 6, 16, 4);
            //canvas.DrawLine(16, 4, 18, 0);

            //double[] xs = { -5, 5, -5, 5, 0, 2, -2, 1.2 };
            //double[] ys = { 10, 10, -10, -10, 0, 4, -4, -3.1};

            double[] xs = { -3, -2, -1, 0, 1, 2, 3 };
            double[] ys = { 9, 4, 1, 0, 1, 4, 9 };


            Transformer transformer = new Transformer(canvas);
            transformer.TrasnformCoordinates(xs, ys);

            canvas.Render();



        }
    }
}
