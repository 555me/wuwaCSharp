using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.PerformanceExceed;

public class PerfExceedSample
{
	public int TotalActive;

	public int TotalScalability;

	public int TotalParticles;

	public int TotalEmitters;

	public List<PerfExceedAssetInfo> Assets = new List<PerfExceedAssetInfo>();

	public int GetValue(PerfExceedSubMetric metric)
	{
		return metric switch
		{
			PerfExceedSubMetric.Particles => TotalParticles, 
			PerfExceedSubMetric.Emitters => TotalEmitters, 
			PerfExceedSubMetric.Active => TotalActive, 
			PerfExceedSubMetric.Scalability => TotalScalability, 
			_ => 0, 
		};
	}

	public List<PerfExceedAssetInfo> GetTopAssets(PerfExceedSubMetric metric, int topN)
	{
		if (Assets.Count == 0)
		{
			return new List<PerfExceedAssetInfo>();
		}
		List<PerfExceedAssetInfo> list = new List<PerfExceedAssetInfo>(Assets);
		list.Sort((PerfExceedAssetInfo a, PerfExceedAssetInfo b) =>
		{
			int num = b.GetSortValue(metric).CompareTo(a.GetSortValue(metric));
			return (num == 0) ? StringComparer.Ordinal.Compare(a.AssetId, b.AssetId) : num;
		});
		if (list.Count > topN)
		{
			list.RemoveRange(topN, list.Count - topN);
		}
		return list;
	}

	public List<string> GetTopAssetNames(PerfExceedSubMetric metric, int topN)
	{
		return GetTopAssets(metric, topN).ConvertAll((PerfExceedAssetInfo info) => info.AssetName);
	}

	public List<string> GetTopAssetIds(PerfExceedSubMetric metric, int topN)
	{
		return GetTopAssets(metric, topN).ConvertAll((PerfExceedAssetInfo info) => info.AssetId);
	}
}
