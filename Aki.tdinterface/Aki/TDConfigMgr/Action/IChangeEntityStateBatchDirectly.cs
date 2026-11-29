using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IChangeEntityStateBatchDirectly : ChangeEntityState
{
	protected new Aki.TDConfigMgr.Action.Fb.IChangeEntityStateBatchDirectly? FbInstance;

	protected new IChangeEntityStateBatchDirectly_SetValue? PocoInterface;

	public override EChangeEntityState Type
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

	public override int EntityId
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

	public virtual List<int> EntityIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityIds;
			}
			return PocoInterface?.EntityIds;
		}
		set
		{
			GetOrCreatePoco().EntityIds = value;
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

	public virtual bool? DelayChange
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DelayChange;
			}
			return PocoInterface?.DelayChange;
		}
		set
		{
			GetOrCreatePoco().DelayChange = value;
		}
	}

	private IChangeEntityStateBatchDirectly_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IChangeEntityStateBatchDirectly 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IChangeEntityStateBatchDirectly_SetValue());
	}

	public static IChangeEntityStateBatchDirectly Create(Aki.TDConfigMgr.Action.Fb.IChangeEntityStateBatchDirectly? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IChangeEntityStateBatchDirectly
		{
			FbInstance = instance
		};
	}

	public static IChangeEntityStateBatchDirectly CreateFromSetValue(IChangeEntityStateBatchDirectly_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IChangeEntityStateBatchDirectly
		{
			PocoInterface = value
		};
	}

	public new IChangeEntityStateBatchDirectly_SetValue ToSetValue()
	{
		return new IChangeEntityStateBatchDirectly_SetValue
		{
			Type = Type,
			EntityId = EntityId,
			EntityIds = EntityIds,
			State = State,
			DelayChange = DelayChange
		};
	}
}
