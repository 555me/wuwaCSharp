using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ChangeNpcPerformState : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ChangeNpcPerformState? FbInstance;

	protected ChangeNpcPerformState_SetValue? PocoInterface;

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

	public virtual string State
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.State;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.State;
		}
		set
		{
			GetOrCreatePoco().State = value;
		}
	}

	private ChangeNpcPerformState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ChangeNpcPerformState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ChangeNpcPerformState_SetValue());
	}

	public static ChangeNpcPerformState Create(Aki.TDConfigMgr.Action.Fb.ChangeNpcPerformState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ChangeNpcPerformState
		{
			FbInstance = instance
		};
	}

	public static ChangeNpcPerformState CreateFromSetValue(ChangeNpcPerformState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ChangeNpcPerformState
		{
			PocoInterface = value
		};
	}

	public ChangeNpcPerformState_SetValue ToSetValue()
	{
		return new ChangeNpcPerformState_SetValue
		{
			EntityId = EntityId,
			State = State
		};
	}
}
