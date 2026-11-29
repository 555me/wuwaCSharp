namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ISkillUseTypeRoleSkillT
{
	public ESkillUseType Type { get; set; }

	public int SkillId { get; set; }

	public ISkillUseTypeRoleSkillT()
	{
		Type = ESkillUseType.RoleSkill;
		SkillId = 0;
	}
}
