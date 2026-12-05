using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IActorLookAtEntityData : IActorLookAtLockable
{
	protected new Aki.TDConfigMgr.Action.Fb.IActorLookAtEntityData? FbInstance;

	protected new IActorLookAtEntityData_SetValue? PocoInterface;

	public override EActorLookAtMode Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EActorLookAtMode.Talker;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override bool? Lock
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Lock;
			}
			return PocoInterface?.Lock;
		}
		set
		{
			GetOrCreatePoco().Lock = value;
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

	private IActorLookAtEntityData_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IActorLookAtEntityData 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IActorLookAtEntityData_SetValue());
	}

	public static IActorLookAtEntityData Create(Aki.TDConfigMgr.Action.Fb.IActorLookAtEntityData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IActorLookAtEntityData
		{
			FbInstance = instance
		};
	}

	public static IActorLookAtEntityData CreateFromSetValue(IActorLookAtEntityData_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IActorLookAtEntityData
		{
			PocoInterface = value
		};
	}

	public new IActorLookAtEntityData_SetValue ToSetValue()
	{
		return new IActorLookAtEntityData_SetValue
		{
			Type = Type,
			Lock = Lock,
			EntityId = EntityId
		};
	}
}
