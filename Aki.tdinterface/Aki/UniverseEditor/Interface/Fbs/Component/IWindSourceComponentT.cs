namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWindSourceComponentT
{
	public bool Disabled { get; set; }

	public IWindDirectionalT WindSource { get; set; }

	public byte NullMask { get; set; }

	public IWindSourceComponentT()
	{
		Disabled = false;
		WindSource = null;
		NullMask = 0;
	}
}
