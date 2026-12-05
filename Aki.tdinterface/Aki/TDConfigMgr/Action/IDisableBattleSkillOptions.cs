using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IDisableBattleSkillOptionsConverter))]
public class IDisableBattleSkillOptions
{
	protected Aki.TDConfigMgr.Action.Fb.IDisableBattleSkillOptions? FbInstance;

	protected IDisableBattleSkillOptions_SetValue? PocoInterface;

	private IDisableCharacterSectionalSkillOption _IsDisableCharacterSectionalSkillCache;

	private bool _IsDisableCharacterSectionalSkillInited;

	public virtual bool? IsDisablePhantomSkill
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsDisablePhantomSkill;
			}
			return PocoInterface?.IsDisablePhantomSkill;
		}
		set
		{
			GetOrCreatePoco().IsDisablePhantomSkill = value;
		}
	}

	public virtual bool? IsDisableCharacterSkill
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsDisableCharacterSkill;
			}
			return PocoInterface?.IsDisableCharacterSkill;
		}
		set
		{
			GetOrCreatePoco().IsDisableCharacterSkill = value;
		}
	}

	public virtual IDisableCharacterSectionalSkillOption? IsDisableCharacterSectionalSkill
	{
		get
		{
			if (_IsDisableCharacterSectionalSkillInited)
			{
				return _IsDisableCharacterSectionalSkillCache;
			}
			_IsDisableCharacterSectionalSkillInited = true;
			if (FbInstance != null)
			{
				_IsDisableCharacterSectionalSkillCache = IDisableCharacterSectionalSkillOption.Create(FbInstance.IsDisableCharacterSectionalSkill);
			}
			else
			{
				_IsDisableCharacterSectionalSkillCache = PocoInterface?.IsDisableCharacterSectionalSkill;
			}
			return _IsDisableCharacterSectionalSkillCache;
		}
		set
		{
			GetOrCreatePoco().IsDisableCharacterSectionalSkill = value;
			_IsDisableCharacterSectionalSkillInited = false;
		}
	}

	private IDisableBattleSkillOptions_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDisableBattleSkillOptions 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDisableBattleSkillOptions_SetValue());
	}

	public static IDisableBattleSkillOptions Create(Aki.TDConfigMgr.Action.Fb.IDisableBattleSkillOptions? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDisableBattleSkillOptions
		{
			FbInstance = instance
		};
	}

	public static IDisableBattleSkillOptions CreateFromSetValue(IDisableBattleSkillOptions_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDisableBattleSkillOptions
		{
			PocoInterface = value
		};
	}

	public IDisableBattleSkillOptions_SetValue ToSetValue()
	{
		return new IDisableBattleSkillOptions_SetValue
		{
			IsDisablePhantomSkill = IsDisablePhantomSkill,
			IsDisableCharacterSkill = IsDisableCharacterSkill,
			IsDisableCharacterSectionalSkill = IsDisableCharacterSectionalSkill
		};
	}
}
