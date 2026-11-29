using System.Collections.Generic;

namespace CSharpScript.Game.Render.Effect.DebugTools;

public class EffectStatData
{
	public string Path;

	public double SpawnTime;

	public double MaxUpdateTime;

	public double AvgUpdateTime;

	public double LoopTime;

	public List<double> UpdateTimeArray = new List<double>();

	[StaticVariableRuleIgnore]
	public static readonly string CsvHeader = "Path,SpawnCost(us),AvgUpdateCost(us),MaxUpdateCost(us),LoopTime(ms)\n";

	public string ToCsv()
	{
		List<string> list = new List<string>();
		list.Add(Path);
		list.Add(((int)SpawnTime).ToString());
		list.Add(((int)AvgUpdateTime).ToString());
		list.Add(((int)MaxUpdateTime).ToString());
		list.Add(((int)LoopTime).ToString());
		return string.Join(",", list);
	}

	public EffectStatData(string path, double spawnTime)
	{
		Path = path;
		SpawnTime = spawnTime;
	}

	public void OnStop(double loopTime)
	{
		LoopTime = loopTime;
		MaxUpdateTime = 0.0;
		AvgUpdateTime = 0.0;
		if (UpdateTimeArray.Count <= 0)
		{
			return;
		}
		double num = 0.0;
		for (int i = 0; i < UpdateTimeArray.Count; i++)
		{
			num += UpdateTimeArray[i];
			if (MaxUpdateTime < UpdateTimeArray[i])
			{
				MaxUpdateTime = UpdateTimeArray[i];
			}
		}
		AvgUpdateTime = num / (double)UpdateTimeArray.Count;
	}
}
