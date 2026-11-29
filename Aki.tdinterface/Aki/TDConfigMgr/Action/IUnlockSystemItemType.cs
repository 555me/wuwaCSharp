using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IUnlockSystemItemType
{
	protected Aki.TDConfigMgr.Action.Fb.IUnlockSystemItemType? FbInstance;

	protected IUnlockSystemItemType_SetValue? PocoInterface;

	public virtual EUnlockSystemItemType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EUnlockSystemItemType.CookSystem;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IUnlockSystemItemType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IUnlockSystemItemType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IUnlockSystemItemType_SetValue());
	}

	public static IUnlockSystemItemType Create(Aki.TDConfigMgr.Action.Fb.IUnlockSystemItemType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IUnlockSystemItemType
		{
			FbInstance = instance
		};
	}

	public static IUnlockSystemItemType CreateFromSetValue(IUnlockSystemItemType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IUnlockSystemItemType
		{
			PocoInterface = value
		};
	}

	public IUnlockSystemItemType_SetValue ToSetValue()
	{
		return new IUnlockSystemItemType_SetValue
		{
			Type = Type
		};
	}
}
