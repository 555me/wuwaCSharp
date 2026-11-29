using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IBattleStatePerceptionBehaviorType
{
	protected Aki.TDConfigMgr.Action.Fb.IBattleStatePerceptionBehaviorType? FbInstance;

	protected IBattleStatePerceptionBehaviorType_SetValue? PocoInterface;

	public virtual EBattleStatePerceptionBehavior Type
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

	private IBattleStatePerceptionBehaviorType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBattleStatePerceptionBehaviorType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBattleStatePerceptionBehaviorType_SetValue());
	}

	public static IBattleStatePerceptionBehaviorType Create(Aki.TDConfigMgr.Action.Fb.IBattleStatePerceptionBehaviorType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBattleStatePerceptionBehaviorType
		{
			FbInstance = instance
		};
	}

	public static IBattleStatePerceptionBehaviorType CreateFromSetValue(IBattleStatePerceptionBehaviorType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBattleStatePerceptionBehaviorType
		{
			PocoInterface = value
		};
	}

	public IBattleStatePerceptionBehaviorType_SetValue ToSetValue()
	{
		return new IBattleStatePerceptionBehaviorType_SetValue
		{
			Type = Type
		};
	}
}
