namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMontageConfigT
{
	public EMontageConfigType Type { get; set; }

	public IMontageConfigT()
	{
		Type = EMontageConfigType.Asset;
	}
}
