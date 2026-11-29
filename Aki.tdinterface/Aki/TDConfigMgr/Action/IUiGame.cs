using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IUiGame
{
	protected Aki.TDConfigMgr.Action.Fb.IUiGame? FbInstance;

	protected IUiGame_SetValue? PocoInterface;

	public virtual ESimpleGameplayType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESimpleGameplayType.Cipher;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IUiGame_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IUiGame 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IUiGame_SetValue());
	}

	public static IUiGame Create(Aki.TDConfigMgr.Action.Fb.IUiGame? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IUiGame
		{
			FbInstance = instance
		};
	}

	public static IUiGame CreateFromSetValue(IUiGame_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IUiGame
		{
			PocoInterface = value
		};
	}

	public IUiGame_SetValue ToSetValue()
	{
		return new IUiGame_SetValue
		{
			Type = Type
		};
	}
}
