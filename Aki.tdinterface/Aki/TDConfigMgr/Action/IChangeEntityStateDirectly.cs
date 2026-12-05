using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IChangeEntityStateDirectly : ChangeEntityState
{
	protected new Aki.TDConfigMgr.Action.Fb.IChangeEntityStateDirectly? FbInstance;

	protected new IChangeEntityStateDirectly_SetValue? PocoInterface;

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

	private IChangeEntityStateDirectly_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IChangeEntityStateDirectly 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IChangeEntityStateDirectly_SetValue());
	}

	public static IChangeEntityStateDirectly Create(Aki.TDConfigMgr.Action.Fb.IChangeEntityStateDirectly? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IChangeEntityStateDirectly
		{
			FbInstance = instance
		};
	}

	public static IChangeEntityStateDirectly CreateFromSetValue(IChangeEntityStateDirectly_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IChangeEntityStateDirectly
		{
			PocoInterface = value
		};
	}

	public new IChangeEntityStateDirectly_SetValue ToSetValue()
	{
		return new IChangeEntityStateDirectly_SetValue
		{
			Type = Type,
			EntityId = EntityId,
			State = State,
			DelayChange = DelayChange
		};
	}
}
