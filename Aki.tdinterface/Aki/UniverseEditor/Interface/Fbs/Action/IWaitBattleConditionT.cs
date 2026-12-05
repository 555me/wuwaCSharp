namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IWaitBattleConditionT
{
	public IDetectBattleTagT StateOption { get; set; }

	public IWaitBattleConditionT()
	{
		StateOption = null;
	}
}
