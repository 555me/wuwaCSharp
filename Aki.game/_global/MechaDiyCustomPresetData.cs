using System.Collections.Generic;

public class MechaDiyCustomPresetData : MechaDiyPresetDataBase
{
	protected override void BuildPresetPlans(int modelId, List<MechaPresetPlanData> presetPlans)
	{
		foreach (MechaPresetPlanData presetPlan in MechaSystemModel.Instance.GetDiyData().GetPresetPlans())
		{
			if (presetPlan.GetModelId() == modelId)
			{
				presetPlans.Add(presetPlan);
			}
		}
	}

	protected override void SortPresetPlans(int modelId, List<MechaPresetPlanData> presetPlans)
	{
		presetPlans.Sort((MechaPresetPlanData left, MechaPresetPlanData right) => left.GetId().CompareTo(right.GetId()));
	}
}
