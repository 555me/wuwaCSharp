using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IUnlockCookSystemType
{
	protected Aki.TDConfigMgr.Action.Fb.IUnlockCookSystemType? FbInstance;

	protected IUnlockCookSystemType_SetValue? PocoInterface;

	public virtual EUnlockCookSystemType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EUnlockCookSystemType.UnlockCookBook;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IUnlockCookSystemType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IUnlockCookSystemType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IUnlockCookSystemType_SetValue());
	}

	public static IUnlockCookSystemType Create(Aki.TDConfigMgr.Action.Fb.IUnlockCookSystemType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IUnlockCookSystemType
		{
			FbInstance = instance
		};
	}

	public static IUnlockCookSystemType CreateFromSetValue(IUnlockCookSystemType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IUnlockCookSystemType
		{
			PocoInterface = value
		};
	}

	public IUnlockCookSystemType_SetValue ToSetValue()
	{
		return new IUnlockCookSystemType_SetValue
		{
			Type = Type
		};
	}
}
