namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAirPassageComponentT
{
	public bool Disabled { get; set; }

	public byte NullMask { get; set; }

	public IAirPassageComponentT()
	{
		Disabled = false;
		NullMask = 0;
	}
}
