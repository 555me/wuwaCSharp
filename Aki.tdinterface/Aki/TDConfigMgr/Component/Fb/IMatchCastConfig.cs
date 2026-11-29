using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMatchCastConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMatchCastConfig Instance;

	private List<IMatchSequence>? _MatchSequenceCache;

	private bool _MatchSequenceInited;

	public virtual int Time => Instance.Time;

	public virtual string Spline => Instance.Spline;

	public virtual List<IMatchSequence>? MatchSequence
	{
		get
		{
			if (_MatchSequenceInited)
			{
				return _MatchSequenceCache;
			}
			_MatchSequenceInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int matchSequenceLength = Instance.MatchSequenceLength;
			_MatchSequenceCache = new List<IMatchSequence>(matchSequenceLength);
			for (int i = 0; i < matchSequenceLength; i++)
			{
				_MatchSequenceCache.Add(IMatchSequence.Create(Instance.MatchSequence(i)));
			}
			return _MatchSequenceCache;
		}
	}

	public virtual string? SpeedCurve => Instance.SpeedCurve;

	public static IMatchCastConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IMatchCastConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMatchCastConfig
		{
			Instance = instance.Value
		};
	}
}
