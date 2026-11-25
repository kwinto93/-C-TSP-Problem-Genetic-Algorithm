using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsp.Helpers;

namespace Tsp.Models
{
	public class Individual
	{
		private ulong _overallDistance = 0;

		public ulong OverallDistance
		{
			get { return _overallDistance; }
			set { _overallDistance = value; }
		}

		private ulong _fitness = 0;

		public ulong Fitness
		{
			get { return _fitness; }
			set { _fitness = value; }
		}

		private ulong individualRevision = 1;
		private ulong lastCalculationRevision = 0;

		private CityModel[] _cityModels;

		public CityModel[] CityModels
		{
			get { return _cityModels; }
			set
			{
				individualRevision++;
				_cityModels = value;
			}
		}

		/// <summary>
		/// Fitness function
		/// </summary>
		public ulong CalculateFitness()
		{
			if (individualRevision == lastCalculationRevision)
			{
				return Fitness;
			}

			OverallDistance = 0;
			Fitness = 0;

			if (_cityModels != null)
			{
				// to make less calculations and cache values
				lastCalculationRevision = individualRevision;

				ulong maxDistance = 0;
				for (int i = 0; i < _cityModels.Length - 1; i++) // -1, because we bring one city ahead
				{
					var distance = (ulong)DistanceStaticMemoryCache.GetCachedValueOrCalculate(_cityModels[i], _cityModels[i + 1]);
					OverallDistance += distance;

					if (distance > maxDistance)
					{
						maxDistance = distance;
					}
				}

				// the most important is overall distance, but also we would like to penalize long distance between two cities
				Fitness = OverallDistance + maxDistance * (ulong)_cityModels.Length;
			}

			return Fitness;
		}
	}
}
