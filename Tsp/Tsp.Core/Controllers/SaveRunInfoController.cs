using System;
using System.IO;

namespace Tsp.Controllers;

public class SaveRunInfoController
{
	public void Save(
		string dataFileName,
		long elapsedSeconds,
		int iterationsCount,
		double mutationPropability,
		double crossingProbability,
		int populationSize,
		int maxGenerationsCount,
		int shortestRoute,
		int shortestRouteGeneration,
		double shuffleChunkSize
	)
	{
		var path = "log.csv";
		var isExisting = File.Exists(path);

		StreamWriter streamWriter = new StreamWriter(path, true)
		{
			AutoFlush = true
		};

		if (!isExisting)
		{
			streamWriter.WriteLine(
				"run_date" + ";" +
				"file_name" + ";" +
				"elapsed_seconds" + ";" +
				"iterations_count" + ";" +
				"mutation_probability" + ";" +
				"crossing_probability" + ";" +
				"population_size" + ";" +
				"max_generations" + ";" +
				"shortest_route" + ";" +
				"shortest_route_generation_num" + ";" +
				"average_generation_seconds" + ";" +
				"shuffle_chunk_size");
		}

		streamWriter.WriteLine(
			DateTime.Now.ToString("yyyyMMdd_HHmmss") + ";" +
			dataFileName + ";" +
			elapsedSeconds + ";" +
			iterationsCount + ";" +
			mutationPropability.ToString("F2") + ";" +
			crossingProbability.ToString("F2") + ";" +
			populationSize + ";" +
			maxGenerationsCount + ";" +
			shortestRoute + ";" +
			shortestRouteGeneration + ";" +
			(elapsedSeconds / (double)iterationsCount).ToString("F2") + ";" +
			shuffleChunkSize.ToString("F2")
			);

		streamWriter.Close();
	}
}
