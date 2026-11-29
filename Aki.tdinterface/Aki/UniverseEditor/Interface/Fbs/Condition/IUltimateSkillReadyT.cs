namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IUltimateSkillReadyT
{
	public ESkillReadyType Type { get; set; }

	public IUltimateSkillReadyT()
	{
		Type = ESkillReadyType.UltimateSkill;
	}
}
