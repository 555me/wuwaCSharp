using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class INotifyMonsterPerception : ISendBattleStateType
{
	protected new Aki.TDConfigMgr.Action.Fb.INotifyMonsterPerception? FbInstance;

	protected new INotifyMonsterPerception_SetValue? PocoInterface;

	public override ESetBattleStateType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESetBattleStateType.SetBattleTag;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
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

	public virtual IBattleStatePerceptionBehaviorType PerceptionBehaviorOption
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PerceptionBehaviorOption;
			}
			return PocoInterface?.PerceptionBehaviorOption;
		}
		set
		{
			GetOrCreatePoco().PerceptionBehaviorOption = value;
		}
	}

	private INotifyMonsterPerception_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INotifyMonsterPerception 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INotifyMonsterPerception_SetValue());
	}

	public static INotifyMonsterPerception Create(Aki.TDConfigMgr.Action.Fb.INotifyMonsterPerception? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INotifyMonsterPerception
		{
			FbInstance = instance
		};
	}

	public static INotifyMonsterPerception CreateFromSetValue(INotifyMonsterPerception_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INotifyMonsterPerception
		{
			PocoInterface = value
		};
	}

	public new INotifyMonsterPerception_SetValue ToSetValue()
	{
		return new INotifyMonsterPerception_SetValue
		{
			Type = Type,
			EntityIds = EntityIds,
			PerceptionBehaviorOption = PerceptionBehaviorOption
		};
	}
}
