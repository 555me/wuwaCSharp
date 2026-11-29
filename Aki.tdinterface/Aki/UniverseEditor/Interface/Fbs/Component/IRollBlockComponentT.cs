namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRollBlockComponentT
{
	public bool Disabled { get; set; }

	public byte NullMask { get; set; }

	public IRollBlockComponentT()
	{
		Disabled = false;
		NullMask = 0;
	}
}
