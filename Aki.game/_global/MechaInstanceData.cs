using System.Collections.Generic;
using Aki.Protocol;

public class MechaInstanceData : MechaBaseData
{
	public MechaInstanceData(int modelId)
		: base(modelId)
	{
	}

	public override bool IsTrialMecha()
	{
		return false;
	}

	public override int GetEntityRoleId()
	{
		return MechaSystemConfig.Instance.GetBindRoleId(ModelId);
	}

	public void RefreshGrowth(int level, IDictionary<int, int>? skillLevels)
	{
		SetLevel(level);
		SkillData.RefreshSkillLevels(skillLevels);
		AttributeData.ClearLevelAttr();
	}

	public void RefreshLevelAttr(int level, IEnumerable<ArrayIntInt>? basePropList, IEnumerable<ArrayIntInt>? addPropList)
	{
		AttributeData.SetLevelAttr(level, basePropList, addPropList);
	}

	public void RefreshLevelUp(int level, IEnumerable<ArrayIntInt>? basePropList, IEnumerable<ArrayIntInt>? addPropList)
	{
		SetLevel(level);
		AttributeData.SetLevelAttr(level, basePropList, addPropList);
	}

	public void RefreshSkillUp(int skillId, int level)
	{
		SkillData.SetSkillLevel(skillId, level);
	}

	public void RefreshFreeStuntWheelSlots(IReadOnlyList<int> freeStuntSlots)
	{
		StuntData.RefreshFreeStuntWheelSlots(freeStuntSlots);
	}

	public void RefreshDynamicStuntMap(IReadOnlyList<int> dynamicStunts)
	{
		StuntData.RefreshDynamicStuntMap(dynamicStunts);
	}
}
