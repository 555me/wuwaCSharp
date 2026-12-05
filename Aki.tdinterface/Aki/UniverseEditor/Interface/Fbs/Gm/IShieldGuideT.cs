namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class IShieldGuideT
{
	public EGmCommand Type { get; set; }

	public bool IsShield { get; set; }

	public IShieldGuideT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
		IsShield = false;
	}
}
