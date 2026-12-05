using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMatchCastConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IMatchCastConfig? FbInstance;

	protected IMatchCastConfig_SetValue? PocoInterface;

	private List<IMatchSequence>? _MatchSequenceCache;

	private bool _MatchSequenceInited;

	public virtual int Time
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Time;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Time;
		}
		set
		{
			GetOrCreatePoco().Time = value;
		}
	}

	public virtual string Spline
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Spline;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Spline;
		}
		set
		{
			GetOrCreatePoco().Spline = value;
		}
	}

	public virtual List<IMatchSequence>? MatchSequence
	{
		get
		{
			if (_MatchSequenceInited)
			{
				return _MatchSequenceCache;
			}
			_MatchSequenceInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IMatchSequence> matchSequence = FbInstance.MatchSequence;
				if (matchSequence != null)
				{
					_MatchSequenceCache = new List<IMatchSequence>(matchSequence.Count);
					for (int i = 0; i < matchSequence.Count; i++)
					{
						_MatchSequenceCache.Add(IMatchSequence.Create(matchSequence[i]));
					}
				}
			}
			else
			{
				_MatchSequenceCache = PocoInterface?.MatchSequence;
			}
			return _MatchSequenceCache;
		}
		set
		{
			GetOrCreatePoco().MatchSequence = value;
			_MatchSequenceInited = false;
		}
	}

	public virtual string? SpeedCurve
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SpeedCurve;
			}
			return PocoInterface?.SpeedCurve;
		}
		set
		{
			GetOrCreatePoco().SpeedCurve = value;
		}
	}

	private IMatchCastConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMatchCastConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMatchCastConfig_SetValue());
	}

	public static IMatchCastConfig Create(Aki.TDConfigMgr.Component.Fb.IMatchCastConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMatchCastConfig
		{
			FbInstance = instance
		};
	}

	public static IMatchCastConfig CreateFromSetValue(IMatchCastConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMatchCastConfig
		{
			PocoInterface = value
		};
	}

	public IMatchCastConfig_SetValue ToSetValue()
	{
		return new IMatchCastConfig_SetValue
		{
			Time = Time,
			Spline = Spline,
			MatchSequence = MatchSequence,
			SpeedCurve = SpeedCurve
		};
	}
}
