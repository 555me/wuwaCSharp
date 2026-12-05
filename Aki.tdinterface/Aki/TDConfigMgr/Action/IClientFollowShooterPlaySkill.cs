using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IClientFollowShooterPlaySkill : IClientFollowShooterLeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IClientFollowShooterPlaySkill? FbInstance;

	protected new IClientFollowShooterPlaySkill_SetValue? PocoInterface;

	public override EClientFollowShooterLeisureInteractType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EClientFollowShooterLeisureInteractType.PlayAnimation;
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

	private IClientFollowShooterPlaySkill_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IClientFollowShooterPlaySkill 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IClientFollowShooterPlaySkill_SetValue());
	}

	public static IClientFollowShooterPlaySkill Create(Aki.TDConfigMgr.Action.Fb.IClientFollowShooterPlaySkill? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IClientFollowShooterPlaySkill
		{
			FbInstance = instance
		};
	}

	public static IClientFollowShooterPlaySkill CreateFromSetValue(IClientFollowShooterPlaySkill_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IClientFollowShooterPlaySkill
		{
			PocoInterface = value
		};
	}

	public new IClientFollowShooterPlaySkill_SetValue ToSetValue()
	{
		return new IClientFollowShooterPlaySkill_SetValue
		{
			Type = Type,
			SkillId = SkillId
		};
	}
}
