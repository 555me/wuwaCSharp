namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ISkillReadyTypeT
{
	public ESkillReadyType Type { get; set; }

	public ISkillReadyTypeT()
	{
		Type = ESkillReadyType.UltimateSkill;
	}
}
