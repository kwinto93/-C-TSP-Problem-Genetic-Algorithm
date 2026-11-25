using System;
using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using Tsp.Models;

namespace Tsp.Helpers;

public static class DistanceStaticMemoryCache
{
	private static double[,] _cache;

	public static double GetCachedValueOrCalculate(CityModel city1, CityModel city2)
	{
		if (_cache == null)
		{
			throw new Exception("Cache is not initialized!");
		}

		var distance = _cache[city1.CityNumber, city2.CityNumber];
		if (distance <= 0)
		{
			// let's try alternative combination of ids
			distance = _cache[city2.CityNumber, city1.CityNumber];
			if (distance > 0)
			{
				// set the same for both to save on computation of sqrt
				_cache[city1.CityNumber, city2.CityNumber] = distance;
			}
		}

		if (distance <= 0)
		{
			distance = Math.Sqrt(Math.Pow(city2.CityX - city1.CityX, 2) + Math.Pow(city2.CityY - city1.CityY, 2));
			_cache[city1.CityNumber, city2.CityNumber] = distance;
		}

		return distance;
	}

	public static void Init(int citiesNumber)
	{
		_cache = null;
		_cache = new double[citiesNumber, citiesNumber];
	}

	private class CacheHit
	{
		/// <summary>
		/// key contains array of related cities, which we use to calculate distance
		/// </summary>
		public HashSet<int> Key = new HashSet<int>();
		public double Distance = -1;
	}
}
