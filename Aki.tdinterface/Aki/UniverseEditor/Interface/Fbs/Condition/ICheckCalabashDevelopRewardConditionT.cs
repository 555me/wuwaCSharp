namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckCalabashDevelopRewardConditionT
{
	public ECondition Type { get; set; }

	public int MonsterId { get; set; }

	public ECalabashDevelop Develop { get; set; }

	public ICheckCalabashDevelopRewardConditionT()
	{
		Type = ECondition.CompareVar;
		MonsterId = 0;
		Develop = ECalabashDevelop.None;
	}
}
