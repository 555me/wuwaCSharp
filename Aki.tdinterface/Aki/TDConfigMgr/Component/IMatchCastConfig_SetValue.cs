using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IMatchCastConfig_SetValue
{
	public int Time;

	public string Spline;

	public List<IMatchSequence>? MatchSequence;

	public string? SpeedCurve;
}
