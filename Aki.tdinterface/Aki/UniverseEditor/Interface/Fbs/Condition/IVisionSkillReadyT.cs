namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IVisionSkillReadyT
{
	public ESkillReadyType Type { get; set; }

	public IVisionSkillReadyT()
	{
		Type = ESkillReadyType.UltimateSkill;
	}
}
