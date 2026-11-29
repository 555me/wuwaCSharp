namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class ISetUnopenedAreaPullbackT
{
	public EGmCommand Type { get; set; }

	public bool IsOpen { get; set; }

	public ISetUnopenedAreaPullbackT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
		IsOpen = false;
	}
}
