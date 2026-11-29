namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IWaitUntilLevelSequenceReachMarkT
{
	public int EntityId { get; set; }

	public string Mark { get; set; }

	public IWaitUntilLevelSequenceReachMarkT()
	{
		EntityId = 0;
		Mark = null;
	}
}
