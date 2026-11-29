using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SheriffChangeCriminalState : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SheriffChangeCriminalState? FbInstance;

	protected SheriffChangeCriminalState_SetValue? PocoInterface;

	public virtual int CriminalId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CriminalId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.CriminalId;
		}
		set
		{
			GetOrCreatePoco().CriminalId = value;
		}
	}

	public virtual ESheriffCriminalState CriminalState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CriminalState;
			}
			if (PocoInterface == null)
			{
				return (ESheriffCriminalState)0;
			}
			return PocoInterface.CriminalState;
		}
		set
		{
			GetOrCreatePoco().CriminalState = value;
		}
	}

	private SheriffChangeCriminalState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SheriffChangeCriminalState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SheriffChangeCriminalState_SetValue());
	}

	public static SheriffChangeCriminalState Create(Aki.TDConfigMgr.Action.Fb.SheriffChangeCriminalState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SheriffChangeCriminalState
		{
			FbInstance = instance
		};
	}

	public static SheriffChangeCriminalState CreateFromSetValue(SheriffChangeCriminalState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SheriffChangeCriminalState
		{
			PocoInterface = value
		};
	}

	public SheriffChangeCriminalState_SetValue ToSetValue()
	{
		return new SheriffChangeCriminalState_SetValue
		{
			CriminalId = CriminalId,
			CriminalState = CriminalState
		};
	}
}
