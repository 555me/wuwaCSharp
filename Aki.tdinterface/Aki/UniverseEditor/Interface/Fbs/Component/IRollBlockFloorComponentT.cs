namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRollBlockFloorComponentT
{
	public bool Disabled { get; set; }

	public byte NullMask { get; set; }

	public IRollBlockFloorComponentT()
	{
		Disabled = false;
		NullMask = 0;
	}
}
