namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class IGmCommandT
{
	public EGmCommand Type { get; set; }

	public IGmCommandT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
	}
}
