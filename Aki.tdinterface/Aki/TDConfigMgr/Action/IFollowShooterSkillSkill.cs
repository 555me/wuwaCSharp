using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFollowShooterSkillSkill : IExecClientBattleActionType
{
	protected new Aki.TDConfigMgr.Action.Fb.IFollowShooterSkillSkill? FbInstance;

	protected new IFollowShooterSkillSkill_SetValue? PocoInterface;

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

	public virtual int SkillId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SkillId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SkillId;
		}
		set
		{
			GetOrCreatePoco().SkillId = value;
		}
	}

	private IFollowShooterSkillSkill_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFollowShooterSkillSkill 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFollowShooterSkillSkill_SetValue());
	}

	public static IFollowShooterSkillSkill Create(Aki.TDConfigMgr.Action.Fb.IFollowShooterSkillSkill? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFollowShooterSkillSkill
		{
			FbInstance = instance
		};
	}

	public static IFollowShooterSkillSkill CreateFromSetValue(IFollowShooterSkillSkill_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFollowShooterSkillSkill
		{
			PocoInterface = value
		};
	}

	public new IFollowShooterSkillSkill_SetValue ToSetValue()
	{
		return new IFollowShooterSkillSkill_SetValue
		{
			Type = Type,
			SkillId = SkillId
		};
	}
}
