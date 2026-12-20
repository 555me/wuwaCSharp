using System;
using System.Collections.Generic;
using System.Text.Json;
using CSharpScript.Core.Common;
using UnrealEngine;

namespace CSharpScript.Game.Module.PerformanceExceed;

public class NiagaraMetricProvider : IPerfExceedMetricProvider
{
	private readonly PerfExceedSample TotalsSample = new PerfExceedSample();

	public string Name => "niagara";

	public int SampleIntervalMs => 500;

	public PerfExceedSample? Sample()
	{
		UWorld world = GlobalData.World;
		if (world == null)
		{
			return null;
		}
		bool flag = UNiagaraPerfExceedLibrary.CaptureTotals(world, ref TotalsSample.TotalActive, ref TotalsSample.TotalScalability, ref TotalsSample.TotalParticles, ref TotalsSample.TotalEmitters);
		GC.KeepAlive(world);
		if (!flag)
		{
			return null;
		}
		return TotalsSample;
	}

	public PerfExceedPayload? BuildPayload(PerfExceedSubMetric subMetric)
	{
		PerfExceedSample perfExceedSample = CaptureDetails();
		if (perfExceedSample == null)
		{
			return null;
		}
		return BuildPayloadFromSample(perfExceedSample, subMetric);
	}

	public static PerfExceedSample? CaptureDetails()
	{
		UWorld world = GlobalData.World;
		if (world == null)
		{
			return null;
		}
		string text = UNiagaraPerfExceedLibrary.Capture(world);
		GC.KeepAlive(world);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		return Json.Parse<PerfExceedSample>(text, (JsonSerializerOptions)null) ?? throw new InvalidOperationException("PerfExceed plugin snapshot deserialization failed");
	}

	public static PerfExceedPayload BuildPayloadFromSample(PerfExceedSample sample, PerfExceedSubMetric subMetric)
	{
		List<PerfExceedAssetInfo> topAssets = sample.GetTopAssets(subMetric, 10);
		List<PerfExceedAssetInfo> list = new List<PerfExceedAssetInfo>(topAssets);
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		foreach (PerfExceedAssetInfo item in topAssets)
		{
			hashSet.Add(item.AssetId);
		}
		AppendInstancePeakAssets(sample, PerfExceedSubMetric.Particles, list, hashSet);
		AppendInstancePeakAssets(sample, PerfExceedSubMetric.Emitters, list, hashSet);
		string value = Json.Stringify((object)ConvertTopList(list, subMetric), (JsonSerializerOptions)null);
		if (string.IsNullOrEmpty(value))
		{
			throw new InvalidOperationException("PerfExceed Top10 JSON serialization failed");
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>
		{
			{
				"s_metric",
				MetricName(subMetric)
			},
			{ "i_total_active", sample.TotalActive },
			{ "i_total_scalability", sample.TotalScalability },
			{ "i_total_particles", sample.TotalParticles },
			{ "i_total_emitters", sample.TotalEmitters },
			{
				"i_threshold",
				PerfExceedThresholds.GetThreshold(subMetric)
			}
		};
		dictionary["s_top1_asset"] = ((topAssets.Count > 0) ? topAssets[0].AssetName : "");
		dictionary["i_top1_count"] = ((topAssets.Count > 0) ? topAssets[0].GetSortValue(subMetric) : 0);
		dictionary["s_top10_json"] = value;
		return new PerfExceedPayload
		{
			EventName = PerfExceedEventNames.GetEventName(subMetric),
			Fields = dictionary
		};
	}

	private static void AppendInstancePeakAssets(PerfExceedSample sample, PerfExceedSubMetric metric, List<PerfExceedAssetInfo> candidates, HashSet<string> identities)
	{
		List<PerfExceedAssetInfo> list = new List<PerfExceedAssetInfo>();
		foreach (PerfExceedAssetInfo asset in sample.Assets)
		{
			int? num = ((metric == PerfExceedSubMetric.Particles) ? asset.MaxInstanceParticles : asset.MaxInstanceEmitters);
			if (num.HasValue && num.Value > 0)
			{
				list.Add(asset);
			}
		}
		list.Sort((PerfExceedAssetInfo a, PerfExceedAssetInfo b) =>
		{
			int? num3 = ((metric == PerfExceedSubMetric.Particles) ? a.MaxInstanceParticles : a.MaxInstanceEmitters);
			int num4 = ((metric == PerfExceedSubMetric.Particles) ? b.MaxInstanceParticles : b.MaxInstanceEmitters).GetValueOrDefault().CompareTo(num3.GetValueOrDefault());
			return (num4 == 0) ? StringComparer.Ordinal.Compare(a.AssetId, b.AssetId) : num4;
		});
		for (int num2 = 0; num2 < Math.Min(10, list.Count); num2++)
		{
			if (identities.Add(list[num2].AssetId))
			{
				candidates.Add(list[num2]);
			}
		}
	}

	private static List<PerfExceedTopAssetInfo> ConvertTopList(List<PerfExceedAssetInfo> topAssets, PerfExceedSubMetric metric)
	{
		List<PerfExceedTopAssetInfo> list = new List<PerfExceedTopAssetInfo>(topAssets.Count);
		foreach (PerfExceedAssetInfo topAsset in topAssets)
		{
			list.Add(new PerfExceedTopAssetInfo
			{
				s_asset = topAsset.AssetName,
				s_asset_path = topAsset.AssetPath,
				i_count = topAsset.GetSortValue(metric),
				i_particles = topAsset.Particles,
				i_emitters = topAsset.Emitters,
				i_active = topAsset.ActiveInstances,
				i_scalability = topAsset.ScalabilityInstances,
				i_max_instance_particles = topAsset.MaxInstanceParticles,
				i_max_instance_emitters = topAsset.MaxInstanceEmitters
			});
		}
		return list;
	}

	public static string MetricName(PerfExceedSubMetric metric)
	{
		return metric switch
		{
			PerfExceedSubMetric.Particles => "niagara_particles", 
			PerfExceedSubMetric.Emitters => "niagara_emitters", 
			PerfExceedSubMetric.Active => "niagara_active", 
			PerfExceedSubMetric.Scalability => "niagara_scalability", 
			_ => "niagara_unknown", 
		};
	}
}
