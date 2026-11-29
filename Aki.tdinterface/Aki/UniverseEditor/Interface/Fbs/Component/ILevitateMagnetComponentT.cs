namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ILevitateMagnetComponentT
{
	public bool Disabled { get; set; }

	public int MoveSpeed { get; set; }

	public int Test { get; set; }

	public byte NullMask { get; set; }

	public ILevitateMagnetComponentT()
	{
		Disabled = false;
		MoveSpeed = 0;
		Test = 0;
		NullMask = 0;
	}
}
