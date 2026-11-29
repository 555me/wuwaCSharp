using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISkillBtnEffectBase
{
	protected Aki.TDConfigMgr.Action.Fb.ISkillBtnEffectBase? FbInstance;

	protected ISkillBtnEffectBase_SetValue? PocoInterface;

	public virtual ESkillBtnEffectType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESkillBtnEffectType.MusicBattleBtnEffect;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISkillBtnEffectBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISkillBtnEffectBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISkillBtnEffectBase_SetValue());
	}

	public static ISkillBtnEffectBase Create(Aki.TDConfigMgr.Action.Fb.ISkillBtnEffectBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISkillBtnEffectBase
		{
			FbInstance = instance
		};
	}

	public static ISkillBtnEffectBase CreateFromSetValue(ISkillBtnEffectBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISkillBtnEffectBase
		{
			PocoInterface = value
		};
	}

	public ISkillBtnEffectBase_SetValue ToSetValue()
	{
		return new ISkillBtnEffectBase_SetValue
		{
			Type = Type
		};
	}
}
