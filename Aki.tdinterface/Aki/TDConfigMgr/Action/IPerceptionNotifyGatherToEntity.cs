using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPerceptionNotifyGatherToEntity : IBattleStatePerceptionBehaviorType
{
	protected new Aki.TDConfigMgr.Action.Fb.IPerceptionNotifyGatherToEntity? FbInstance;

	protected new IPerceptionNotifyGatherToEntity_SetValue? PocoInterface;

	public override EBattleStatePerceptionBehavior Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EBattleStatePerceptionBehavior.NotifyGatherToPlayer;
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

	private IPerceptionNotifyGatherToEntity_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPerceptionNotifyGatherToEntity 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPerceptionNotifyGatherToEntity_SetValue());
	}

	public static IPerceptionNotifyGatherToEntity Create(Aki.TDConfigMgr.Action.Fb.IPerceptionNotifyGatherToEntity? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPerceptionNotifyGatherToEntity
		{
			FbInstance = instance
		};
	}

	public static IPerceptionNotifyGatherToEntity CreateFromSetValue(IPerceptionNotifyGatherToEntity_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPerceptionNotifyGatherToEntity
		{
			PocoInterface = value
		};
	}

	public new IPerceptionNotifyGatherToEntity_SetValue ToSetValue()
	{
		return new IPerceptionNotifyGatherToEntity_SetValue
		{
			Type = Type,
			EntityId = EntityId
		};
	}
}
