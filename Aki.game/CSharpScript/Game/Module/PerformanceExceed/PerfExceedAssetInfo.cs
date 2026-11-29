namespace CSharpScript.Game.Module.PerformanceExceed;

public class PerfExceedAssetInfo
{
	public string AssetName = "";

	public string AssetPath = "";

	public int Particles;

	public int Emitters;

	public int? MaxInstanceParticles;

	public int? MaxInstanceEmitters;

	public int ActiveInstances;

	public int ScalabilityInstances;

	public int TotalInstances;

	public string AssetId
	{
		get
		{
			if (string.IsNullOrEmpty(AssetPath))
			{
				return "name:" + AssetName;
			}
			return AssetPath;
		}
	}

	public int GetSortValue(PerfExceedSubMetric metric)
	{
		return metric switch
		{
			PerfExceedSubMetric.Particles => Particles, 
			PerfExceedSubMetric.Emitters => Emitters, 
			PerfExceedSubMetric.Active => ActiveInstances, 
			PerfExceedSubMetric.Scalability => ScalabilityInstances, 
			_ => 0, 
		};
	}
}
