namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITalkBackgroundImageByMcGenderT
{
	public ETalkBackgroundType Type { get; set; }

	public string ImageAssetMale { get; set; }

	public string ImageAssetFemale { get; set; }

	public ITalkBackgroundImageByMcGenderT()
	{
		Type = ETalkBackgroundType.Clean;
		ImageAssetMale = null;
		ImageAssetFemale = null;
	}
}
