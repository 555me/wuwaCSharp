namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICustomScreenBackgroundImageT
{
	public ECustomScreenType Type { get; set; }

	public string BackgroundImagePath { get; set; }

	public ICustomScreenBackgroundImageT()
	{
		Type = ECustomScreenType.Spine;
		BackgroundImagePath = null;
	}
}
