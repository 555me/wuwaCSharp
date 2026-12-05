using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IReduceTimeT
{
	public EChangeTimerType Type { get; set; }

	public int Time { get; set; }

	public TVarRefUnion VarForTime { get; set; }

	public IChangeTimerUiConfigT UiConfig { get; set; }

	public byte NullMask { get; set; }

	public IReduceTimeT()
	{
		Type = EChangeTimerType.Add;
		Time = 0;
		VarForTime = null;
		UiConfig = new IChangeTimerUiConfigT();
		NullMask = 0;
	}
}
