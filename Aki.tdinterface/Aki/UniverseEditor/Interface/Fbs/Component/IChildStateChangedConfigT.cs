namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IChildStateChangedConfigT
{
	public string State { get; set; }

	public IDelayChangeStateT DelayChangeState { get; set; }

	public IChildStateChangedConfigT()
	{
		State = null;
		DelayChangeState = null;
	}
}
