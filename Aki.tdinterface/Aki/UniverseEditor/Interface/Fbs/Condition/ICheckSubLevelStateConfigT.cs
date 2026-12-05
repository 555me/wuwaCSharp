namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckSubLevelStateConfigT
{
	public string SubLevelName { get; set; }

	public ESubLevelState SubLevelState { get; set; }

	public ICheckSubLevelStateConfigT()
	{
		SubLevelName = null;
		SubLevelState = ESubLevelState.Enable;
	}
}
