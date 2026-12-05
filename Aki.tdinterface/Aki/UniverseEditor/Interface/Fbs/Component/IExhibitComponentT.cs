namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IExhibitComponentT
{
	public bool Disabled { get; set; }

	public TExhibitConfigUnion ExhibitConfig { get; set; }

	public byte NullMask { get; set; }

	public IExhibitComponentT()
	{
		Disabled = false;
		ExhibitConfig = null;
		NullMask = 0;
	}
}
