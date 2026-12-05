namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class ISavePlayerDataT
{
	public EGmCommand Type { get; set; }

	public ISavePlayerDataT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
	}
}
