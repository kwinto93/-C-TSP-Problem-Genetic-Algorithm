using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Tsp.Models;

namespace Tsp.Controllers
{
    public class DrawingCitiesController
    {
        private readonly CityModel[] _cities;

        public DrawingCitiesController(CityModel[] cities)
        {
            _cities = cities;
        }

        private Line CreatePoint(int x, int y)
        {
            var point = new Line();
            point.StrokeThickness = 1;
            point.Stroke = Brushes.Black;

            point.StartPoint = new Point(x, y);
            point.EndPoint = new Point(x + 1, y + 1);

            return point;
        }

        private Line CreateLine(int x1, int x2, int y1, int y2)
        {
            var line = new Line();
            line.StrokeThickness = 1;
            line.Stroke = Brushes.Black;

            line.StartPoint = new Point(x1, y1);
            line.EndPoint = new Point(x2, y2);

            return line;
        }

        public void DrawPoints(Grid destination)
        {
            ClearAll(destination);
            for (var i = 0; i < _cities.Length; i++)
            {
                var point = CreatePoint((int) _cities[i].CityX, (int) _cities[i].CityY);

                destination.Children.Add(point);
            }
        }

        public void DrawRoutes(Grid destination)
        {
            ClearAll(destination);
            for (var i = 0; i < _cities.Length - 1; i++)
            {
                destination.Children.Add(CreateLine((int) _cities[i].CityX, (int) _cities[i + 1].CityX,
                    (int) _cities[i].CityY, (int) _cities[i + 1].CityY));
            }

            // last connection
            destination.Children.Add(CreateLine((int) _cities[0].CityX, (int) _cities[_cities.Length - 1].CityX,
                (int) _cities[0].CityY, (int) _cities[_cities.Length - 1].CityY));
        }

        public RenderTargetBitmap GenerateBitmap(int width, int height)
        {
            var bmp = new RenderTargetBitmap(new PixelSize(Convert.ToInt32(width + 1 + 0.01*width), Convert.ToInt32(height + 1 + 0.01*height)));
            var pen = new Pen(Brushes.Black, 1);

            using (var g = bmp.CreateDrawingContext())
            {
                g.FillRectangle(Brushes.White, new Rect(0, 0, bmp.PixelSize.Width, bmp.PixelSize.Height));

                for (var i = 0; i < _cities.Length - 1; i++)
                {
                    g.DrawLine(pen, new Point((int) _cities[i].CityX, (int) _cities[i].CityY), new Point((int) _cities[i + 1].CityX,
                        (int) _cities[i + 1].CityY));
                }

                // last connection
                g.DrawLine(pen, new Point((int)_cities[0].CityX, (int)_cities[0].CityY),
                    new Point((int)_cities[_cities.Length - 1].CityX, (int)_cities[_cities.Length - 1].CityY));
            }

            return bmp;
        }

        public void ClearAll(Grid destination)
        {
            destination.Children.Clear();
        }
    }
}