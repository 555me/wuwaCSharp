using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ChangeTimer : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ChangeTimer? FbInstance;

	protected ChangeTimer_SetValue? PocoInterface;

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

	public virtual IChangeTimerType ChangeType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ChangeType;
			}
			return PocoInterface?.ChangeType;
		}
		set
		{
			GetOrCreatePoco().ChangeType = value;
		}
	}

	private ChangeTimer_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ChangeTimer 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ChangeTimer_SetValue());
	}

	public static ChangeTimer Create(Aki.TDConfigMgr.Action.Fb.ChangeTimer? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ChangeTimer
		{
			FbInstance = instance
		};
	}

	public static ChangeTimer CreateFromSetValue(ChangeTimer_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ChangeTimer
		{
			PocoInterface = value
		};
	}

	public ChangeTimer_SetValue ToSetValue()
	{
		return new ChangeTimer_SetValue
		{
			TimerType = TimerType,
			ChangeType = ChangeType
		};
	}
}
