namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDropComponentT
{
	public bool Disabled { get; set; }

	public byte NullMask { get; set; }

	public IDropComponentT()
	{
		Disabled = false;
		NullMask = 0;
	}
}
