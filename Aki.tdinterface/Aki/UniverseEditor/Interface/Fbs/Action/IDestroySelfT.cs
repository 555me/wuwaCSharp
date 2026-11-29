namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDestroySelfT
{
	public bool DelayDestroy { get; set; }

	public byte NullMask { get; set; }

	public IDestroySelfT()
	{
		DelayDestroy = false;
		NullMask = 0;
	}
}
