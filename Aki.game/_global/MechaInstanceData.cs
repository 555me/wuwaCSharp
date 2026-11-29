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

	public void RefreshGrowth(int level, IDictionary<int, int>? skillLevels)
	{
		SetLevel(level);
		SkillData.RefreshSkillLevels(skillLevels);
		AttributeData.ClearLevelBaseAttr();
	}

	public void RefreshLevelAttr(int level, IEnumerable<ArrayIntInt>? propList)
	{
		AttributeData.SetLevelBaseAttr(level, propList);
	}

	public void RefreshAddAttr(IEnumerable<ArrayIntInt>? propList)
	{
		AttributeData.RefreshAddAttr(propList);
	}

	public void RefreshLevelUp(int level, IEnumerable<ArrayIntInt>? propList)
	{
		SetLevel(level);
		AttributeData.SetLevelBaseAttr(level, propList);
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
