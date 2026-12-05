namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class IShowTipsViewT
{
	public EGmCommand Type { get; set; }

	public bool IsShield { get; set; }

	public IShowTipsViewT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
		IsShield = false;
	}
}
