using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ToggleTimerPauseState : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ToggleTimerPauseState? FbInstance;

	protected ToggleTimerPauseState_SetValue? PocoInterface;

	public virtual ETimerType TimerType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TimerType;
			}
			if (PocoInterface == null)
			{
				return ETimerType.CountDownChallenge;
			}
			return PocoInterface.TimerType;
		}
		set
		{
			GetOrCreatePoco().TimerType = value;
		}
	}

	public virtual bool IsPause
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsPause;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsPause;
		}
		set
		{
			GetOrCreatePoco().IsPause = value;
		}
	}

	private ToggleTimerPauseState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ToggleTimerPauseState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ToggleTimerPauseState_SetValue());
	}

	public static ToggleTimerPauseState Create(Aki.TDConfigMgr.Action.Fb.ToggleTimerPauseState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ToggleTimerPauseState
		{
			FbInstance = instance
		};
	}

	public static ToggleTimerPauseState CreateFromSetValue(ToggleTimerPauseState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ToggleTimerPauseState
		{
			PocoInterface = value
		};
	}

	public ToggleTimerPauseState_SetValue ToSetValue()
	{
		return new ToggleTimerPauseState_SetValue
		{
			TimerType = TimerType,
			IsPause = IsPause
		};
	}
}
