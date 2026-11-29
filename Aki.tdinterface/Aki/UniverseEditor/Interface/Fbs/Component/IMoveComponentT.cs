namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMoveComponentT
{
	public bool Disabled { get; set; }

	public float InitSpeed { get; set; }

	public byte NullMask { get; set; }

	public IMoveComponentT()
	{
		Disabled = false;
		InitSpeed = 0f;
		NullMask = 0;
	}
}
