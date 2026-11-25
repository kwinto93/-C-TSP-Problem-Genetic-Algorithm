using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsp.Models
{
	public class Population
	{
		private List<Individual> _individuals;

		public Population(List<Individual> individuals)
		{
			_individuals = individuals;
		}

		public Individual[] GetIndividualsCopy()
		{
			return _individuals.ToArray();
		}

		/// <summary>
		/// Returns best fitness value (minimal value of fitness function) and it owner
		/// </summary>
		/// <returns>Item1 - Best fitness value
		/// Item2 - Best fitness individual</returns>
		public Tuple<ulong, Individual, double, ulong> GetBestFitness()
		{
			Individual ind = _individuals[0];
			ind.CalculateFitness();

			ulong minFitness = ind.Fitness;
			ulong averageFitness = 0;
			ulong maxFitness = 0;
			double count = 0;

			foreach (var individual in _individuals)
			{
				individual.CalculateFitness();

				if (individual.Fitness < minFitness)
				{
					minFitness = individual.Fitness;
					ind = individual;
				}
				if (individual.Fitness > maxFitness)
					maxFitness = individual.Fitness;

				averageFitness += individual.Fitness;
				count++;
			}

			return new Tuple<ulong, Individual, double, ulong>(minFitness, ind, (averageFitness / count), maxFitness);
		}
	}
}
