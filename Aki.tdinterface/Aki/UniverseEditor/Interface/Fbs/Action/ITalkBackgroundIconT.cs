namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITalkBackgroundIconT
{
	public ETalkBackgroundType Type { get; set; }

	public string ImageAsset { get; set; }

	public ITalkBackgroundIconT()
	{
		Type = ETalkBackgroundType.Clean;
		ImageAsset = null;
	}
}
