namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckPlayerSkillReadyConditionT
{
	public ECondition Type { get; set; }

	public TSkillReadyOptionUnion SkillOption { get; set; }

	public ICheckPlayerSkillReadyConditionT()
	{
		Type = ECondition.CompareVar;
		SkillOption = null;
	}
}
