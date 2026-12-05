namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPortalComponentT
{
	public bool Disabled { get; set; }

	public TPortalConfigUnion Config { get; set; }

	public byte NullMask { get; set; }

	public IPortalComponentT()
	{
		Disabled = false;
		Config = null;
		NullMask = 0;
	}
}
