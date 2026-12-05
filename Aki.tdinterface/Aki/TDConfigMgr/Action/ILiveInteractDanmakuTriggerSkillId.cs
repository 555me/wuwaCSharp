using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILiveInteractDanmakuTriggerSkillId : ILiveInteractDanmakuTrigger
{
	protected new Aki.TDConfigMgr.Action.Fb.ILiveInteractDanmakuTriggerSkillId? FbInstance;

	protected new ILiveInteractDanmakuTriggerSkillId_SetValue? PocoInterface;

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

	private ILiveInteractDanmakuTriggerSkillId_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILiveInteractDanmakuTriggerSkillId 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILiveInteractDanmakuTriggerSkillId_SetValue());
	}

	public static ILiveInteractDanmakuTriggerSkillId Create(Aki.TDConfigMgr.Action.Fb.ILiveInteractDanmakuTriggerSkillId? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILiveInteractDanmakuTriggerSkillId
		{
			FbInstance = instance
		};
	}

	public static ILiveInteractDanmakuTriggerSkillId CreateFromSetValue(ILiveInteractDanmakuTriggerSkillId_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILiveInteractDanmakuTriggerSkillId
		{
			PocoInterface = value
		};
	}

	public new ILiveInteractDanmakuTriggerSkillId_SetValue ToSetValue()
	{
		return new ILiveInteractDanmakuTriggerSkillId_SetValue
		{
			Type = Type,
			SkillId = SkillId
		};
	}
}
