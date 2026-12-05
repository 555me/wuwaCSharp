namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IActorStateComponentT
{
	public bool Disabled { get; set; }

	public string InitState { get; set; }

	public byte NullMask { get; set; }

	public IActorStateComponentT()
	{
		Disabled = false;
		InitState = null;
		NullMask = 0;
	}
}
