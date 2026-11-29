using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IUseSkillCheckByFollowShooterSkillId : IUseSkillCheckBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.IUseSkillCheckByFollowShooterSkillId? FbInstance;

	protected new IUseSkillCheckByFollowShooterSkillId_SetValue? PocoInterface;

	public override EUseSkillCheckType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EUseSkillCheckType.CheckSkillGenre;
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

	private IUseSkillCheckByFollowShooterSkillId_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IUseSkillCheckByFollowShooterSkillId 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IUseSkillCheckByFollowShooterSkillId_SetValue());
	}

	public static IUseSkillCheckByFollowShooterSkillId Create(Aki.TDConfigMgr.Quest.Fb.IUseSkillCheckByFollowShooterSkillId? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IUseSkillCheckByFollowShooterSkillId
		{
			FbInstance = instance
		};
	}

	public static IUseSkillCheckByFollowShooterSkillId CreateFromSetValue(IUseSkillCheckByFollowShooterSkillId_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IUseSkillCheckByFollowShooterSkillId
		{
			PocoInterface = value
		};
	}

	public new IUseSkillCheckByFollowShooterSkillId_SetValue ToSetValue()
	{
		return new IUseSkillCheckByFollowShooterSkillId_SetValue
		{
			Type = Type,
			SkillId = SkillId
		};
	}
}
