namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMontageRegisteredT
{
	public EMontageConfigType Type { get; set; }

	public IMontageIdT MontageId { get; set; }

	public IMontageRegisteredT()
	{
		Type = EMontageConfigType.Asset;
		MontageId = null;
	}
}
