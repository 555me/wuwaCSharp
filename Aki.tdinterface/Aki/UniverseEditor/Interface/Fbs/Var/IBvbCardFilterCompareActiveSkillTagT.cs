namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IBvbCardFilterCompareActiveSkillTagT
{
	public EBvbCardFilterType Type { get; set; }

	public int ActiveSkillTag { get; set; }

	public IBvbCardFilterCompareActiveSkillTagT()
	{
		Type = EBvbCardFilterType.CompareCost;
		ActiveSkillTag = 0;
	}
}
