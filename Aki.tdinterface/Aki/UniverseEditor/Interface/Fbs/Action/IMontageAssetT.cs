namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMontageAssetT
{
	public EMontageConfigType Type { get; set; }

	public string Asset { get; set; }

	public IMontageAssetT()
	{
		Type = EMontageConfigType.Asset;
		Asset = null;
	}
}
