using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IUseSkillQuestConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public ESkillType SkillType { get; set; }

	public int SkillId { get; set; }

	public TUseSkillCheckUnion Check { get; set; }

	public bool IsWaitFinish { get; set; }

	public byte NullMask { get; set; }

	public IUseSkillQuestConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		SkillType = ESkillType.NormalSkill;
		SkillId = 0;
		Check = null;
		IsWaitFinish = false;
		NullMask = 0;
	}
}
