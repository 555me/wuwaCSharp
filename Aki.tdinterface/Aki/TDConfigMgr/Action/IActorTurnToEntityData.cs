using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IActorTurnToEntityData : IActorTurnToData
{
	protected new Aki.TDConfigMgr.Action.Fb.IActorTurnToEntityData? FbInstance;

	protected new IActorTurnToEntityData_SetValue? PocoInterface;

	public override EActorTurnToMode Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EActorTurnToMode.Talker;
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

	private IActorTurnToEntityData_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IActorTurnToEntityData 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IActorTurnToEntityData_SetValue());
	}

	public static IActorTurnToEntityData Create(Aki.TDConfigMgr.Action.Fb.IActorTurnToEntityData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IActorTurnToEntityData
		{
			FbInstance = instance
		};
	}

	public static IActorTurnToEntityData CreateFromSetValue(IActorTurnToEntityData_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IActorTurnToEntityData
		{
			PocoInterface = value
		};
	}

	public new IActorTurnToEntityData_SetValue ToSetValue()
	{
		return new IActorTurnToEntityData_SetValue
		{
			Type = Type,
			EntityId = EntityId
		};
	}
}
