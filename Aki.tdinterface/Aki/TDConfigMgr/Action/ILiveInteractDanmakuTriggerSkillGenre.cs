using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILiveInteractDanmakuTriggerSkillGenre : ILiveInteractDanmakuTrigger
{
	protected new Aki.TDConfigMgr.Action.Fb.ILiveInteractDanmakuTriggerSkillGenre? FbInstance;

	protected new ILiveInteractDanmakuTriggerSkillGenre_SetValue? PocoInterface;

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

	public virtual int SkillGenre
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SkillGenre;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SkillGenre;
		}
		set
		{
			GetOrCreatePoco().SkillGenre = value;
		}
	}

	private ILiveInteractDanmakuTriggerSkillGenre_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILiveInteractDanmakuTriggerSkillGenre 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILiveInteractDanmakuTriggerSkillGenre_SetValue());
	}

	public static ILiveInteractDanmakuTriggerSkillGenre Create(Aki.TDConfigMgr.Action.Fb.ILiveInteractDanmakuTriggerSkillGenre? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILiveInteractDanmakuTriggerSkillGenre
		{
			FbInstance = instance
		};
	}

	public static ILiveInteractDanmakuTriggerSkillGenre CreateFromSetValue(ILiveInteractDanmakuTriggerSkillGenre_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILiveInteractDanmakuTriggerSkillGenre
		{
			PocoInterface = value
		};
	}

	public new ILiveInteractDanmakuTriggerSkillGenre_SetValue ToSetValue()
	{
		return new ILiveInteractDanmakuTriggerSkillGenre_SetValue
		{
			Type = Type,
			SkillGenre = SkillGenre
		};
	}
}
