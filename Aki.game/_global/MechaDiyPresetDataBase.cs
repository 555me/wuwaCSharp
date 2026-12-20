using System.Collections.Generic;
using Aki.Config;

public abstract class MechaDiyPresetDataBase
{
	private int ModelId;

	private int CurIndex = -1;

	private readonly List<MechaPresetPlanData> PresetPlans = new List<MechaPresetPlanData>();

	public int PresetPlansMaxCount { get; private set; }

	public void Refresh(int modelId)
	{
		int presetId = GetCurrentPreset()?.GetId() ?? 0;
		bool flag = ModelId != modelId;
		List<MechaPresetPlanData> list = new List<MechaPresetPlanData>();
		BuildPresetPlans(modelId, list);
		SortPresetPlans(modelId, list);
		ModelId = modelId;
		PresetPlans.Clear();
		PresetPlans.AddRange(list);
		CurIndex = (flag ? GetDefaultIndex() : RestoreCurIndex(presetId));
		PresetPlansMaxCount = ConfigCommonParamById.GetIntConfig("MechaCustomPresetMax").GetValueOrDefault();
	}

	public int GetModelId()
	{
		return ModelId;
	}

	public IReadOnlyList<MechaPresetPlanData> GetPresetPlans()
	{
		return PresetPlans;
	}

	public int GetCurIndex()
	{
		return CurIndex;
	}

	public MechaPresetPlanData? GetCurrentPreset()
	{
		if (CurIndex < 0 || CurIndex >= PresetPlans.Count)
		{
			return null;
		}
		return PresetPlans[CurIndex];
	}

	public bool TrySetCurIndex(int index)
	{
		if (index < 0 || index >= PresetPlans.Count)
		{
			return false;
		}
		CurIndex = index;
		return true;
	}

	protected abstract void BuildPresetPlans(int modelId, List<MechaPresetPlanData> presetPlans);

	protected abstract void SortPresetPlans(int modelId, List<MechaPresetPlanData> presetPlans);

	private int RestoreCurIndex(int presetId)
	{
		if (presetId != 0)
		{
			for (int i = 0; i < PresetPlans.Count; i++)
			{
				if (PresetPlans[i].GetId() == presetId)
				{
					return i;
				}
			}
		}
		return GetDefaultIndex();
	}

	private int GetDefaultIndex()
	{
		if (PresetPlans.Count <= 0)
		{
			return -1;
		}
		return 0;
	}
}
