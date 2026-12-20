using System;
using System.Collections.Generic;
using Aki.Config;

public class MechaDiyRecommendedPresetData : MechaDiyPresetDataBase
{
	private readonly record struct RecommendedPresetMeta(bool IfShowModel, int SortWeight);

	private readonly Dictionary<int, RecommendedPresetMeta> PresetMetaMap = new Dictionary<int, RecommendedPresetMeta>();

	private MechaSuitData? BaseSuit;

	public void SetBaseSuit(MechaSuitData? suitData)
	{
		BaseSuit = suitData;
	}

	protected override void BuildPresetPlans(int modelId, List<MechaPresetPlanData> presetPlans)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		PresetMetaMap.Clear();
		IReadOnlyList<MechaPreset> allRecommendPresetConfigs = MechaSystemConfig.Instance.GetAllRecommendPresetConfigs();
		if (allRecommendPresetConfigs == null)
		{
			return;
		}
		foreach (MechaPreset item in allRecommendPresetConfigs)
		{
			MechaPreset current = item;
			if (current.ModelId == modelId)
			{
				MechaSuitData mechaSuitData = MechaSystemUtil.BuildSuitDataFromPreset(current.Id);
				if (mechaSuitData != null)
				{
					Dictionary<int, MechaPresetPartRow> partRowMap = GetPartRowMap(current.Id);
					FillUnconfiguredParts(mechaSuitData, partRowMap);
					MechaPresetPlanData mechaPresetPlanData = new MechaPresetPlanData(current.Id, current.ModelId, mechaSuitData);
					mechaPresetPlanData.SetName(ConfigMultiTextLang.GetLocalTextNew(current.Name, (string)null) ?? string.Empty);
					mechaPresetPlanData.SetIcon(current.Icon ?? string.Empty);
					mechaPresetPlanData.SetPartRowMap(partRowMap);
					PresetMetaMap[current.Id] = new RecommendedPresetMeta(current.IfShowModel, current.SortWeight);
					presetPlans.Add(mechaPresetPlanData);
				}
			}
		}
	}

	protected override void SortPresetPlans(int modelId, List<MechaPresetPlanData> presetPlans)
	{
		presetPlans.Sort((MechaPresetPlanData left, MechaPresetPlanData right) =>
		{
			RecommendedPresetMeta recommendedPresetMeta = PresetMetaMap[left.GetId()];
			int num = PresetMetaMap[right.GetId()].SortWeight.CompareTo(recommendedPresetMeta.SortWeight);
			return (num == 0) ? left.GetId().CompareTo(right.GetId()) : num;
		});
	}

	public bool ShouldShowModel(MechaPresetPlanData? preset)
	{
		if (preset != null && PresetMetaMap.TryGetValue(preset.GetId(), out var value))
		{
			return value.IfShowModel;
		}
		return false;
	}

	private Dictionary<int, MechaPresetPartRow> GetPartRowMap(int presetId)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, MechaPresetPartRow> dictionary = new Dictionary<int, MechaPresetPartRow>();
		IReadOnlyList<MechaPresetPart> presetPartConfigList = MechaSystemConfig.Instance.GetPresetPartConfigList(presetId);
		if (presetPartConfigList == null)
		{
			return dictionary;
		}
		foreach (MechaPresetPart item in presetPartConfigList)
		{
			MechaPresetPart current = item;
			if (!dictionary.ContainsKey(current.PartTypeId))
			{
				dictionary[current.PartTypeId] = new MechaPresetPartRow(current.PartId, current.ChromaId, MechaSystemUtil.BuildDyeZoneColors(current) ?? Array.Empty<int>());
			}
		}
		return dictionary;
	}

	private void FillUnconfiguredParts(MechaSuitData suitData, Dictionary<int, MechaPresetPartRow> partRowMap)
	{
		if (BaseSuit == null)
		{
			return;
		}
		for (int i = 1; i <= 5; i++)
		{
			partRowMap.TryGetValue(i, out var value);
			if (value.PartId != 0)
			{
				continue;
			}
			int partId = BaseSuit.GetPartId(i);
			if (value.ChromaId == 0)
			{
				int[] zoneColors = value.ZoneColors;
				if (zoneColors == null || zoneColors.Length <= 0)
				{
					MechaPartPaintData partPaint = BaseSuit.GetPartPaint(partId);
					suitData.SetAppearance(i, partId, partPaint?.GetChromaId() ?? 0, partPaint?.GetZoneColors());
					continue;
				}
			}
			suitData.SetAppearance(i, partId, value.ChromaId, value.ZoneColors);
		}
	}
}
