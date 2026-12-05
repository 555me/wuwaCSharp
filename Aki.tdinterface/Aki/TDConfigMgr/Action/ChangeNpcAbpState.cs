using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ChangeNpcAbpState : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ChangeNpcAbpState? FbInstance;

	protected ChangeNpcAbpState_SetValue? PocoInterface;

	public virtual int EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
		}
	}

	public virtual string AbpState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AbpState;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.AbpState;
		}
		set
		{
			GetOrCreatePoco().AbpState = value;
		}
	}

	private ChangeNpcAbpState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ChangeNpcAbpState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ChangeNpcAbpState_SetValue());
	}

	public static ChangeNpcAbpState Create(Aki.TDConfigMgr.Action.Fb.ChangeNpcAbpState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ChangeNpcAbpState
		{
			FbInstance = instance
		};
	}

	public static ChangeNpcAbpState CreateFromSetValue(ChangeNpcAbpState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ChangeNpcAbpState
		{
			PocoInterface = value
		};
	}

	public ChangeNpcAbpState_SetValue ToSetValue()
	{
		return new ChangeNpcAbpState_SetValue
		{
			EntityId = EntityId,
			AbpState = AbpState
		};
	}
}
