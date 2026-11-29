using System.Collections.Generic;
using Aki.Config;

public class MechaDiyRecommendedPresetData : MechaDiyPresetDataBase
{
	private readonly record struct RecommendedPresetMeta(bool IfShowModel, int SortWeight);

	private readonly Dictionary<int, RecommendedPresetMeta> PresetMetaMap = new Dictionary<int, RecommendedPresetMeta>();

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
					MechaPresetPlanData mechaPresetPlanData = new MechaPresetPlanData(current.Id, current.ModelId, mechaSuitData);
					mechaPresetPlanData.SetName(ConfigMultiTextLang.GetLocalTextNew(current.Name, (string)null) ?? string.Empty);
					mechaPresetPlanData.SetIcon(current.Icon ?? string.Empty);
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
}
