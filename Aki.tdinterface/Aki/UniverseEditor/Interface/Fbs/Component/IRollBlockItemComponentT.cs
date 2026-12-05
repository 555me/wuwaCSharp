namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRollBlockItemComponentT
{
	public bool Disabled { get; set; }

	public byte NullMask { get; set; }

	public IRollBlockItemComponentT()
	{
		Disabled = false;
		NullMask = 0;
	}
}
