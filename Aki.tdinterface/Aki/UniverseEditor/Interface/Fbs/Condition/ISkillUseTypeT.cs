namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ISkillUseTypeT
{
	public ESkillUseType Type { get; set; }

	public ISkillUseTypeT()
	{
		Type = ESkillUseType.RoleSkill;
	}
}
