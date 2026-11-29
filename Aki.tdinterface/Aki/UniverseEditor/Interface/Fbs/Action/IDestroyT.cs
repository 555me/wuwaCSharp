namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDestroyT
{
	public bool DelayDestroy { get; set; }

	public byte NullMask { get; set; }

	public IDestroyT()
	{
		DelayDestroy = false;
		NullMask = 0;
	}
}
