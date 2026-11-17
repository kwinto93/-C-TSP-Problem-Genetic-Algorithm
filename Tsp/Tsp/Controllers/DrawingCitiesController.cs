using System;
using System.Collections.Generic;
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
        private readonly double _scale;
        private readonly double _maxX;

        public DrawingCitiesController(CityModel[] cities, double scale = 1d)
        {
            _cities = cities;
            _scale = scale;

            foreach (var city in cities)
            {
                if (city.CityX > _maxX)
                    _maxX = city.CityX;
            }
        }

        /// <summary>
        /// Scale that fits all cities into width x height, keeping proportions
        /// (coords are expected to be minimalized, so they start at 0,0)
        /// </summary>
        public static double FitScale(IEnumerable<CityModel> cities, double width, double height)
        {
            double maxX = 0d, maxY = 0d;
            foreach (var city in cities)
            {
                if (city.CityX > maxX)
                    maxX = city.CityX;

                if (city.CityY > maxY)
                    maxY = city.CityY;
            }

            if (maxX <= 0d && maxY <= 0d)
                return 1d;

            // map is drawn rotated (see X/Y below): CityY spans the width, CityX the height
            var scaleX = maxY > 0d ? width / maxY : double.MaxValue;
            var scaleY = maxX > 0d ? height / maxX : double.MaxValue;

            return Math.Min(scaleX, scaleY);
        }

        // TSP files (e.g. national TSPs from math.uwaterloo.ca) store latitude first and longitude second,
        // so the map is rotated by 90 degrees: longitude goes right, latitude goes up (north at the top)
        private int X(CityModel city)
        {
            return (int) (city.CityY * _scale);
        }

        private int Y(CityModel city)
        {
            return (int) ((_maxX - city.CityX) * _scale);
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
                var point = CreatePoint(X(_cities[i]), Y(_cities[i]));

                destination.Children.Add(point);
            }
        }

        public void DrawRoutes(Grid destination)
        {
            ClearAll(destination);
            for (var i = 0; i < _cities.Length - 1; i++)
            {
                destination.Children.Add(CreateLine(X(_cities[i]), X(_cities[i + 1]),
                    Y(_cities[i]), Y(_cities[i + 1])));
            }

            // last connection
            destination.Children.Add(CreateLine(X(_cities[0]), X(_cities[_cities.Length - 1]),
                Y(_cities[0]), Y(_cities[_cities.Length - 1])));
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
                    g.DrawLine(pen, new Point(X(_cities[i]), Y(_cities[i])), new Point(X(_cities[i + 1]),
                        Y(_cities[i + 1])));
                }

                // last connection
                g.DrawLine(pen, new Point(X(_cities[0]), Y(_cities[0])),
                    new Point(X(_cities[_cities.Length - 1]), Y(_cities[_cities.Length - 1])));
            }

            return bmp;
        }

        public void ClearAll(Grid destination)
        {
            destination.Children.Clear();
        }
    }
}