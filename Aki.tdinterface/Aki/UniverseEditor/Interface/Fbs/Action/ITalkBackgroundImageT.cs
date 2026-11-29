namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITalkBackgroundImageT
{
	public ETalkBackgroundType Type { get; set; }

	public string ImageAsset { get; set; }

	public ITalkBackgroundImageT()
	{
		Type = ETalkBackgroundType.Clean;
		ImageAsset = null;
	}
}
