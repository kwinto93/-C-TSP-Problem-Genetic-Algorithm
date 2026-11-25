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
		/// <summary>
		/// Fitness value
		/// </summary>
		private ulong _overallDistance = 0;

		public ulong OverallDistance
		{
			get
			{
				return _overallDistance;
			}
			set { _overallDistance = value; }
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
		public ulong CalculateOverallDistance()
		{
			if (individualRevision == lastCalculationRevision)
			{
				return OverallDistance;
			}

			OverallDistance = 0;
			if (_cityModels != null)
			{
				// to make less calculations and cache values
				lastCalculationRevision = individualRevision;

				for (int i = 0; i < _cityModels.Length - 1; i++) // -1, because we bring one city ahead
				{
					OverallDistance += (ulong)DistanceStaticMemoryCache.GetCachedValueOrCalculate(_cityModels[i], _cityModels[i + 1]);
				}
			}

			return OverallDistance;
		}
	}
}
