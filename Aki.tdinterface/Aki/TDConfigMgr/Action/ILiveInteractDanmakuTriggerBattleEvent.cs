using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILiveInteractDanmakuTriggerBattleEvent : ILiveInteractDanmakuTrigger
{
	protected new Aki.TDConfigMgr.Action.Fb.ILiveInteractDanmakuTriggerBattleEvent? FbInstance;

	protected new ILiveInteractDanmakuTriggerBattleEvent_SetValue? PocoInterface;

	public override ELiveInteractDanmakuTriggerType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELiveInteractDanmakuTriggerType.SkillGenre;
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

	public virtual int BattleEventId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BattleEventId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.BattleEventId;
		}
		set
		{
			GetOrCreatePoco().BattleEventId = value;
		}
	}

	private ILiveInteractDanmakuTriggerBattleEvent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILiveInteractDanmakuTriggerBattleEvent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILiveInteractDanmakuTriggerBattleEvent_SetValue());
	}

	public static ILiveInteractDanmakuTriggerBattleEvent Create(Aki.TDConfigMgr.Action.Fb.ILiveInteractDanmakuTriggerBattleEvent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILiveInteractDanmakuTriggerBattleEvent
		{
			FbInstance = instance
		};
	}

	public static ILiveInteractDanmakuTriggerBattleEvent CreateFromSetValue(ILiveInteractDanmakuTriggerBattleEvent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILiveInteractDanmakuTriggerBattleEvent
		{
			PocoInterface = value
		};
	}

	public new ILiveInteractDanmakuTriggerBattleEvent_SetValue ToSetValue()
	{
		return new ILiveInteractDanmakuTriggerBattleEvent_SetValue
		{
			Type = Type,
			EntityId = EntityId,
			BattleEventId = BattleEventId
		};
	}
}
