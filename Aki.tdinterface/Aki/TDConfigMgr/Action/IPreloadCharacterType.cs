using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPreloadCharacterType
{
	protected Aki.TDConfigMgr.Action.Fb.IPreloadCharacterType? FbInstance;

	protected IPreloadCharacterType_SetValue? PocoInterface;

	public virtual EPreloadObjectType Type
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

	private IPreloadCharacterType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPreloadCharacterType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPreloadCharacterType_SetValue());
	}

	public static IPreloadCharacterType Create(Aki.TDConfigMgr.Action.Fb.IPreloadCharacterType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPreloadCharacterType
		{
			FbInstance = instance
		};
	}

	public static IPreloadCharacterType CreateFromSetValue(IPreloadCharacterType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPreloadCharacterType
		{
			PocoInterface = value
		};
	}

	public IPreloadCharacterType_SetValue ToSetValue()
	{
		return new IPreloadCharacterType_SetValue
		{
			Type = Type
		};
	}
}
