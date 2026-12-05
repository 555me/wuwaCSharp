using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMatchCastConfigT
{
	public int Time { get; set; }

	public string Spline { get; set; }

	public List<IMatchSequenceT> MatchSequence { get; set; }

	public string SpeedCurve { get; set; }

	public byte NullMask { get; set; }

	public IMatchCastConfigT()
	{
		Time = 0;
		Spline = null;
		MatchSequence = null;
		SpeedCurve = null;
		NullMask = 0;
	}
}
