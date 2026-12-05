using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ChangeEntityState : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ChangeEntityState? FbInstance;

	protected ChangeEntityState_SetValue? PocoInterface;

	public virtual EChangeEntityState Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EChangeEntityState.Directly;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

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

	private ChangeEntityState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ChangeEntityState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ChangeEntityState_SetValue());
	}

	public static ChangeEntityState Create(Aki.TDConfigMgr.Action.Fb.ChangeEntityState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ChangeEntityState
		{
			FbInstance = instance
		};
	}

	public static ChangeEntityState CreateFromSetValue(ChangeEntityState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ChangeEntityState
		{
			PocoInterface = value
		};
	}

	public ChangeEntityState_SetValue ToSetValue()
	{
		return new ChangeEntityState_SetValue
		{
			Type = Type,
			EntityId = EntityId
		};
	}
}
