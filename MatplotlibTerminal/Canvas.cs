using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization.Metadata;

namespace MatplotlibTerminal
{
    public  class Canvas
    {
       private readonly char[,] matrix;
       protected internal readonly int _width;
        protected internal readonly int _height;

        public Canvas(int height, int width)
        {
           _width = width;
           _height = height;
           matrix = new char[height, width];

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = '.';
                }
            }
        }

        private void SetPixel(int x, int y, char point)
        {
            int cols = matrix.GetLength(1);
            int rows = matrix.GetLength(0);


            if (x < 0 || y < 0 || x >= cols || y >= rows)
            {
                return;
            }

            matrix[y, x] = point;
        }

        public void Render()
        {
            for (int i = 0; i < matrix.GetLength(0); i++ )
            {
                for (int j = 0; j < matrix.GetLength(1); j++ )
                {
                    Console.Write(matrix[i, j]);
                }

                Console.WriteLine();
            }
        }

        public void DrawHorizontalLine(int x1, int x2, int y, char point)
        {
            int min = Math.Min(x1, x2);
            int max = Math.Max(x1, x2);

            for (int i = min; i <= max; i++)
            {
                SetPixel(i, y, point);
            }
                                                     
        }                      

        public void DrawVerticalLine(int y1, int y2, int x, char point)
        {
            int min = Math.Min(y1, y2);
            int max = Math.Max(y1, y2);

            for (int i = min; i <= max; i++) 
            {
                SetPixel(x, i, point);
            }
        }

        public void DrawLine(int x1, int y1, int x2, int y2)
        {
            int diffX = x2 - x1;
            int diffY = y2 - y1;

            int steps = Math.Max(Math.Abs(diffX), Math.Abs(diffY));

            if (steps == 0) { return; }

            double stepX = (double)diffX / steps;
            double stepY = (double)diffY / steps;


            double currentX = x1;
            double currentY = y1;

            
            for (int i = 0; i <= steps;  i++)
            {

                int roundedX = (int)Math.Round(currentX);
                int roundedY = (int)Math.Round(currentY);

                SetPixel(roundedX, roundedY, '*');

                currentX += stepX;
                currentY += stepY;

            }
        }
    }
}
