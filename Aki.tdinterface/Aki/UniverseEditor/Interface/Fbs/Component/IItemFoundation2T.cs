namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IItemFoundation2T
{
	public bool Disabled { get; set; }

	public TItemFoundationUnion Config { get; set; }

	public byte NullMask { get; set; }

	public IItemFoundation2T()
	{
		Disabled = false;
		Config = null;
		NullMask = 0;
	}
}
