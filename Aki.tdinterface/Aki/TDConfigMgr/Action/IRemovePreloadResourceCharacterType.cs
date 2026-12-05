using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IRemovePreloadResourceCharacterType
{
	protected Aki.TDConfigMgr.Action.Fb.IRemovePreloadResourceCharacterType? FbInstance;

	protected IRemovePreloadResourceCharacterType_SetValue? PocoInterface;

	public virtual ERemovePreloadResourceObjectType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ERemovePreloadResourceObjectType.RemovePreloadResourceTrialCharacter;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IRemovePreloadResourceCharacterType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRemovePreloadResourceCharacterType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRemovePreloadResourceCharacterType_SetValue());
	}

	public static IRemovePreloadResourceCharacterType Create(Aki.TDConfigMgr.Action.Fb.IRemovePreloadResourceCharacterType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRemovePreloadResourceCharacterType
		{
			FbInstance = instance
		};
	}

	public static IRemovePreloadResourceCharacterType CreateFromSetValue(IRemovePreloadResourceCharacterType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRemovePreloadResourceCharacterType
		{
			PocoInterface = value
		};
	}

	public IRemovePreloadResourceCharacterType_SetValue ToSetValue()
	{
		return new IRemovePreloadResourceCharacterType_SetValue
		{
			Type = Type
		};
	}
}
