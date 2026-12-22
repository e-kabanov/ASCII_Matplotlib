using System.Runtime.Serialization;

namespace MatplotlibTerminal
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var canvas = new Canvas(20, 80);

            Transformer transformer = new Transformer(canvas);
           
            (double[] xs, double[] ys) arrays = transformer.DrawFunction(Math.Sin, -10, 10);

            canvas.Render();

            

        }
    }
}
