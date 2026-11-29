using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IGetSkillQuestConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public ESkillType SkillType { get; set; }

	public int SkillId { get; set; }

	public IGetSkillQuestConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		SkillType = ESkillType.NormalSkill;
		SkillId = 0;
	}
}
