using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IWaitT
{
	public float Min { get; set; }

	public float Time { get; set; }

	public bool BanInput { get; set; }

	public IVarIntervalT WaitInterval { get; set; }

	public byte NullMask { get; set; }

	public IWaitT()
	{
		Min = 0f;
		Time = 0f;
		BanInput = false;
		WaitInterval = null;
		NullMask = 0;
	}
}
