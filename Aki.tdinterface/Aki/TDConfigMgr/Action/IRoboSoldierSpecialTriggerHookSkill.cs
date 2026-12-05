using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IRoboSoldierSpecialTriggerHookSkill : IExecClientBattleActionType
{
	protected new Aki.TDConfigMgr.Action.Fb.IRoboSoldierSpecialTriggerHookSkill? FbInstance;

	protected new IRoboSoldierSpecialTriggerHookSkill_SetValue? PocoInterface;

	public override EExecClientBattleActionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EExecClientBattleActionType.SendTagEventToControlCharacter;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int HookEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HookEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.HookEntityId;
		}
		set
		{
			GetOrCreatePoco().HookEntityId = value;
		}
	}

	private IRoboSoldierSpecialTriggerHookSkill_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRoboSoldierSpecialTriggerHookSkill 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRoboSoldierSpecialTriggerHookSkill_SetValue());
	}

	public static IRoboSoldierSpecialTriggerHookSkill Create(Aki.TDConfigMgr.Action.Fb.IRoboSoldierSpecialTriggerHookSkill? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRoboSoldierSpecialTriggerHookSkill
		{
			FbInstance = instance
		};
	}

	public static IRoboSoldierSpecialTriggerHookSkill CreateFromSetValue(IRoboSoldierSpecialTriggerHookSkill_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRoboSoldierSpecialTriggerHookSkill
		{
			PocoInterface = value
		};
	}

	public new IRoboSoldierSpecialTriggerHookSkill_SetValue ToSetValue()
	{
		return new IRoboSoldierSpecialTriggerHookSkill_SetValue
		{
			Type = Type,
			HookEntityId = HookEntityId
		};
	}
}
