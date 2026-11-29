using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMusicBattleBtnEffect : ISkillBtnEffectBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IMusicBattleBtnEffect? FbInstance;

	protected new IMusicBattleBtnEffect_SetValue? PocoInterface;

	public override ESkillBtnEffectType Type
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

	private IMusicBattleBtnEffect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMusicBattleBtnEffect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMusicBattleBtnEffect_SetValue());
	}

	public static IMusicBattleBtnEffect Create(Aki.TDConfigMgr.Action.Fb.IMusicBattleBtnEffect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMusicBattleBtnEffect
		{
			FbInstance = instance
		};
	}

	public static IMusicBattleBtnEffect CreateFromSetValue(IMusicBattleBtnEffect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMusicBattleBtnEffect
		{
			PocoInterface = value
		};
	}

	public new IMusicBattleBtnEffect_SetValue ToSetValue()
	{
		return new IMusicBattleBtnEffect_SetValue
		{
			Type = Type
		};
	}
}
