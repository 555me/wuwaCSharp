namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class IBrokenRockHotFixT
{
	public EGmCommand Type { get; set; }

	public IBrokenRockHotFixT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
	}
}
