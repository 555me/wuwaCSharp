namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IESkillReadyT
{
	public ESkillReadyType Type { get; set; }

	public IESkillReadyT()
	{
		Type = ESkillReadyType.UltimateSkill;
	}
}
