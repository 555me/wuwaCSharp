using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITriggerHookPointSkill : IExecClientBattleActionType
{
	protected new Aki.TDConfigMgr.Action.Fb.ITriggerHookPointSkill? FbInstance;

	protected new ITriggerHookPointSkill_SetValue? PocoInterface;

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

	public virtual int? AssistCharacterId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AssistCharacterId;
			}
			return PocoInterface?.AssistCharacterId;
		}
		set
		{
			GetOrCreatePoco().AssistCharacterId = value;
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

	public virtual EHookTriggerType? SpecTriggerType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SpecTriggerType;
			}
			return PocoInterface?.SpecTriggerType;
		}
		set
		{
			GetOrCreatePoco().SpecTriggerType = value;
		}
	}

	private ITriggerHookPointSkill_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITriggerHookPointSkill 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITriggerHookPointSkill_SetValue());
	}

	public static ITriggerHookPointSkill Create(Aki.TDConfigMgr.Action.Fb.ITriggerHookPointSkill? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITriggerHookPointSkill
		{
			FbInstance = instance
		};
	}

	public static ITriggerHookPointSkill CreateFromSetValue(ITriggerHookPointSkill_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITriggerHookPointSkill
		{
			PocoInterface = value
		};
	}

	public new ITriggerHookPointSkill_SetValue ToSetValue()
	{
		return new ITriggerHookPointSkill_SetValue
		{
			Type = Type,
			AssistCharacterId = AssistCharacterId,
			HookEntityId = HookEntityId,
			SpecTriggerType = SpecTriggerType
		};
	}
}
