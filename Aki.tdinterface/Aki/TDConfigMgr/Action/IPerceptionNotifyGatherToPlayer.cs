using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPerceptionNotifyGatherToPlayer : IBattleStatePerceptionBehaviorType
{
	protected new Aki.TDConfigMgr.Action.Fb.IPerceptionNotifyGatherToPlayer? FbInstance;

	protected new IPerceptionNotifyGatherToPlayer_SetValue? PocoInterface;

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

	private IPerceptionNotifyGatherToPlayer_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPerceptionNotifyGatherToPlayer 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPerceptionNotifyGatherToPlayer_SetValue());
	}

	public static IPerceptionNotifyGatherToPlayer Create(Aki.TDConfigMgr.Action.Fb.IPerceptionNotifyGatherToPlayer? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPerceptionNotifyGatherToPlayer
		{
			FbInstance = instance
		};
	}

	public static IPerceptionNotifyGatherToPlayer CreateFromSetValue(IPerceptionNotifyGatherToPlayer_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPerceptionNotifyGatherToPlayer
		{
			PocoInterface = value
		};
	}

	public new IPerceptionNotifyGatherToPlayer_SetValue ToSetValue()
	{
		return new IPerceptionNotifyGatherToPlayer_SetValue
		{
			Type = Type
		};
	}
}
