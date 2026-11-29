using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class DarkTideSetMapMarkState : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.DarkTideSetMapMarkState? FbInstance;

	protected DarkTideSetMapMarkState_SetValue? PocoInterface;

	public virtual int MapMarkId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MapMarkId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.MapMarkId;
		}
		set
		{
			GetOrCreatePoco().MapMarkId = value;
		}
	}

	public virtual EDarkTideMapMarkStateType StateType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StateType;
			}
			if (PocoInterface == null)
			{
				return EDarkTideMapMarkStateType.Hide;
			}
			return PocoInterface.StateType;
		}
		set
		{
			GetOrCreatePoco().StateType = value;
		}
	}

	private DarkTideSetMapMarkState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("DarkTideSetMapMarkState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new DarkTideSetMapMarkState_SetValue());
	}

	public static DarkTideSetMapMarkState Create(Aki.TDConfigMgr.Action.Fb.DarkTideSetMapMarkState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new DarkTideSetMapMarkState
		{
			FbInstance = instance
		};
	}

	public static DarkTideSetMapMarkState CreateFromSetValue(DarkTideSetMapMarkState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new DarkTideSetMapMarkState
		{
			PocoInterface = value
		};
	}

	public DarkTideSetMapMarkState_SetValue ToSetValue()
	{
		return new DarkTideSetMapMarkState_SetValue
		{
			MapMarkId = MapMarkId,
			StateType = StateType
		};
	}
}
