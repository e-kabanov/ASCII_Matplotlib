using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Text;
using System.Text.Json.Serialization.Metadata;

namespace MatplotlibTerminal
{
    public class Transformer
    {
        Canvas _canvas;
        public Transformer(Canvas canvas)
        {
            _canvas = canvas;
        }
        public void TrasnformCoordinates(double[] xs, double[] ys)
        {
            if (xs.Length != ys.Length ) 
            {
                Console.WriteLine("Массивы разных длин!");
                return;
            }

            else if (xs.Count() == 0 || ys.Count() == 0)
            {
                Console.WriteLine("Переданы пустые массивы!");
                return;
            }

            double xMin = xs.Min();
            double yMin = ys.Min();
            double xMax = xs.Max();
            double yMax = ys.Max();

            int width = _canvas._width;
            int height = _canvas._height;

            for (int i = 0; i < xs.Length - 1; i++)
            {
                {
                   int pX1 = (int)Math.Round((xs[i] - xMin) / (xMax - xMin) * (width - 1));
                   int pY1 = (int)Math.Round((yMax - ys[i]) / (yMax - yMin) * (height - 1));
                   int pX2 = (int)Math.Round((xs[i + 1] - xMin) / (xMax - xMin) * (width - 1));
                   int pY2 = (int)Math.Round((yMax - ys[i+1]) / (yMax - yMin) * (height - 1));

                   _canvas.DrawLine(pX1, pY1, pX2, pY2);
                }
            }
        }

        public (double[], double[]) DrawFunction(Func<double, double> func, int fromRange, int toRange) 
        {
            int from = Math.Abs(fromRange);
            int to = Math.Abs(toRange);

            double step = 0.1;
            int arrLength = (int)((toRange - fromRange) / step);
            double xMin = fromRange;

            double[] xs = new double[arrLength + 1];
            double[] ys = new double[arrLength + 1];

            for (int i = 0; i <= arrLength; i++)
            {
                double x = xMin + i * step;
                xs[i] = x;
                ys[i] = func(x);
            }

            TrasnformCoordinates(xs, ys);

            return (xs, ys);
        }
    }
}
