using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPreloadTrialCharacterForSkill : IPreloadCharacterType
{
	protected new Aki.TDConfigMgr.Action.Fb.IPreloadTrialCharacterForSkill? FbInstance;

	protected new IPreloadTrialCharacterForSkill_SetValue? PocoInterface;

	private List<ICharacterGroupNew> _CharacterGroupNewCache;

	private bool _CharacterGroupNewInited;

	public override EPreloadObjectType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPreloadObjectType.PreloadTrialCharacterForSkill;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<ICharacterGroupNew> CharacterGroupNew
	{
		get
		{
			if (_CharacterGroupNewInited)
			{
				return _CharacterGroupNewCache;
			}
			_CharacterGroupNewInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ICharacterGroupNew> characterGroupNew = FbInstance.CharacterGroupNew;
				if (characterGroupNew != null)
				{
					_CharacterGroupNewCache = new List<ICharacterGroupNew>(characterGroupNew.Count);
					for (int i = 0; i < characterGroupNew.Count; i++)
					{
						_CharacterGroupNewCache.Add(ICharacterGroupNew.Create(characterGroupNew[i]));
					}
				}
			}
			else
			{
				_CharacterGroupNewCache = PocoInterface?.CharacterGroupNew;
			}
			return _CharacterGroupNewCache;
		}
		set
		{
			GetOrCreatePoco().CharacterGroupNew = value;
			_CharacterGroupNewInited = false;
		}
	}

	private IPreloadTrialCharacterForSkill_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPreloadTrialCharacterForSkill 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPreloadTrialCharacterForSkill_SetValue());
	}

	public static IPreloadTrialCharacterForSkill Create(Aki.TDConfigMgr.Action.Fb.IPreloadTrialCharacterForSkill? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPreloadTrialCharacterForSkill
		{
			FbInstance = instance
		};
	}

	public static IPreloadTrialCharacterForSkill CreateFromSetValue(IPreloadTrialCharacterForSkill_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPreloadTrialCharacterForSkill
		{
			PocoInterface = value
		};
	}

	public new IPreloadTrialCharacterForSkill_SetValue ToSetValue()
	{
		return new IPreloadTrialCharacterForSkill_SetValue
		{
			Type = Type,
			CharacterGroupNew = CharacterGroupNew
		};
	}
}
