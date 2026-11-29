using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITriggerMotorSkill : IExecClientBattleActionType
{
	protected new Aki.TDConfigMgr.Action.Fb.ITriggerMotorSkill? FbInstance;

	protected new ITriggerMotorSkill_SetValue? PocoInterface;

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

	public virtual int MotorSkillId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MotorSkillId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.MotorSkillId;
		}
		set
		{
			GetOrCreatePoco().MotorSkillId = value;
		}
	}

	private ITriggerMotorSkill_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITriggerMotorSkill 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITriggerMotorSkill_SetValue());
	}

	public static ITriggerMotorSkill Create(Aki.TDConfigMgr.Action.Fb.ITriggerMotorSkill? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITriggerMotorSkill
		{
			FbInstance = instance
		};
	}

	public static ITriggerMotorSkill CreateFromSetValue(ITriggerMotorSkill_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITriggerMotorSkill
		{
			PocoInterface = value
		};
	}

	public new ITriggerMotorSkill_SetValue ToSetValue()
	{
		return new ITriggerMotorSkill_SetValue
		{
			Type = Type,
			MotorSkillId = MotorSkillId
		};
	}
}
