using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SetSkillBtnEffect : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SetSkillBtnEffect? FbInstance;

	protected SetSkillBtnEffect_SetValue? PocoInterface;

	private IMusicBattleBtnEffect _SkillBtnEffectDataCache;

	private bool _SkillBtnEffectDataInited;

	public virtual ESkillButtonType SkillBtnType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SkillBtnType;
			}
			if (PocoInterface == null)
			{
				return (ESkillButtonType)0;
			}
			return PocoInterface.SkillBtnType;
		}
		set
		{
			GetOrCreatePoco().SkillBtnType = value;
		}
	}

	public virtual IMusicBattleBtnEffect SkillBtnEffectData
	{
		get
		{
			if (_SkillBtnEffectDataInited)
			{
				return _SkillBtnEffectDataCache;
			}
			_SkillBtnEffectDataInited = true;
			if (FbInstance != null)
			{
				_SkillBtnEffectDataCache = IMusicBattleBtnEffect.Create(FbInstance.SkillBtnEffectData);
			}
			else
			{
				_SkillBtnEffectDataCache = PocoInterface?.SkillBtnEffectData;
			}
			return _SkillBtnEffectDataCache;
		}
		set
		{
			GetOrCreatePoco().SkillBtnEffectData = value;
			_SkillBtnEffectDataInited = false;
		}
	}

	public virtual float Time
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Time;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Time;
		}
		set
		{
			GetOrCreatePoco().Time = value;
		}
	}

	private SetSkillBtnEffect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SetSkillBtnEffect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SetSkillBtnEffect_SetValue());
	}

	public static SetSkillBtnEffect Create(Aki.TDConfigMgr.Action.Fb.SetSkillBtnEffect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetSkillBtnEffect
		{
			FbInstance = instance
		};
	}

	public static SetSkillBtnEffect CreateFromSetValue(SetSkillBtnEffect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetSkillBtnEffect
		{
			PocoInterface = value
		};
	}

	public SetSkillBtnEffect_SetValue ToSetValue()
	{
		return new SetSkillBtnEffect_SetValue
		{
			SkillBtnType = SkillBtnType,
			SkillBtnEffectData = SkillBtnEffectData,
			Time = Time
		};
	}
}
