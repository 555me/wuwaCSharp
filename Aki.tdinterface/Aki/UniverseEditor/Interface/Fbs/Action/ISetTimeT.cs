using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetTimeT
{
	public EChangeTimerType Type { get; set; }

	public int Time { get; set; }

	public TVarRefUnion VarForTime { get; set; }

	public byte NullMask { get; set; }

	public ISetTimeT()
	{
		Type = EChangeTimerType.Add;
		Time = 0;
		VarForTime = null;
		NullMask = 0;
	}
}
