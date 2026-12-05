using System;
using System.Collections.Generic;
using System.Text.Json;
using CSharpScript.Core.Common;
using UnrealEngine;

namespace CSharpScript.Game.Module.PerformanceExceed;

public class NiagaraMetricProvider : IPerfExceedMetricProvider
{
	private const int ALL_ASSET_CANDIDATES = int.MaxValue;

	public string Name => "niagara";

	public int SampleIntervalMs => 500;

	public PerfExceedSample? Sample()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		FNiagaraGlobalInfoInHUD globalInfo = UNiagaraFunctionLibrary.GetGlobalInfo();
		TArray<FNiagaraAssetInfoEntry> topNiagaraAssets = UNiagaraFunctionLibrary.GetTopNiagaraAssets(int.MaxValue);
		PerfExceedSample perfExceedSample = new PerfExceedSample
		{
			TotalActive = globalInfo.GlobalTotalActive,
			TotalScalability = globalInfo.GlobalTotalScalability,
			TotalParticles = globalInfo.GlobalTotalParticles,
			TotalEmitters = globalInfo.GlobalTotalEmitters
		};
		if (topNiagaraAssets != null)
		{
			Enumerator<FNiagaraAssetInfoEntry> enumerator = topNiagaraAssets.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					FNiagaraAssetInfoEntry current = enumerator.Current;
					if (!((UnrealScriptStructProxy)(object)current == (UnrealScriptStructProxy)null))
					{
						perfExceedSample.Assets.Add(new PerfExceedAssetInfo
						{
							AssetName = current.AssetName,
							AssetPath = current.AssetPath,
							Particles = current.Particles,
							Emitters = current.Emitters,
							ActiveInstances = current.ActiveInstances,
							ScalabilityInstances = current.ScalabilityInstances,
							TotalInstances = current.TotalInstances
						});
					}
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
		}
		return perfExceedSample;
	}

	public PerfExceedPayload? BuildPayload(PerfExceedSubMetric subMetric)
	{
		PerfExceedSample perfExceedSample = Sample();
		if (perfExceedSample == null)
		{
			return null;
		}
		return BuildPayloadFromSample(perfExceedSample, subMetric);
	}

	public static PerfExceedPayload BuildPayloadFromSample(PerfExceedSample sample, PerfExceedSubMetric subMetric)
	{
		List<PerfExceedAssetInfo> topAssets = sample.GetTopAssets(subMetric, 10);
		string value = Json.Stringify((object)ConvertTopList(topAssets, subMetric), (JsonSerializerOptions)null);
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
				i_scalability = topAsset.ScalabilityInstances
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
