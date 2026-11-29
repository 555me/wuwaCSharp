using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDelayChangeStateT
{
	public float Time { get; set; }

	public string NewState { get; set; }

	public IVarIntervalT DelayInterval { get; set; }

	public bool WaitActionGroupEnd { get; set; }

	public byte NullMask { get; set; }

	public IDelayChangeStateT()
	{
		Time = 0f;
		NewState = null;
		DelayInterval = null;
		WaitActionGroupEnd = false;
		NullMask = 0;
	}
}
