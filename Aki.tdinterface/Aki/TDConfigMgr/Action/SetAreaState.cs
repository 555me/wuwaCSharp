using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SetAreaState : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SetAreaState? FbInstance;

	protected SetAreaState_SetValue? PocoInterface;

	public virtual int AreaId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AreaId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.AreaId;
		}
		set
		{
			GetOrCreatePoco().AreaId = value;
		}
	}

	public virtual int State
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.State;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.State;
		}
		set
		{
			GetOrCreatePoco().State = value;
		}
	}

	private SetAreaState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SetAreaState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SetAreaState_SetValue());
	}

	public static SetAreaState Create(Aki.TDConfigMgr.Action.Fb.SetAreaState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetAreaState
		{
			FbInstance = instance
		};
	}

	public static SetAreaState CreateFromSetValue(SetAreaState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetAreaState
		{
			PocoInterface = value
		};
	}

	public SetAreaState_SetValue ToSetValue()
	{
		return new SetAreaState_SetValue
		{
			AreaId = AreaId,
			State = State
		};
	}
}
