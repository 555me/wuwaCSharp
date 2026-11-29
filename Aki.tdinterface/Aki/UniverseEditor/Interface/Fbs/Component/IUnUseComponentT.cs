namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IUnUseComponentT
{
	public bool Disabled { get; set; }

	public byte NullMask { get; set; }

	public IUnUseComponentT()
	{
		Disabled = false;
		NullMask = 0;
	}
}
