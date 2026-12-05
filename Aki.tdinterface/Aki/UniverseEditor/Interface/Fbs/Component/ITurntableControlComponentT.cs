namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITurntableControlComponentT
{
	public bool Disabled { get; set; }

	public TTurntableControllerUnion Config { get; set; }

	public byte NullMask { get; set; }

	public ITurntableControlComponentT()
	{
		Disabled = false;
		Config = null;
		NullMask = 0;
	}
}
