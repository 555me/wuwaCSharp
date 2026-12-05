namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckFinishLoadingT
{
	public ECondition Type { get; set; }

	public IAllPlayerTypeT CheckTarget { get; set; }

	public ICheckFinishLoadingT()
	{
		Type = ECondition.CompareVar;
		CheckTarget = null;
	}
}
