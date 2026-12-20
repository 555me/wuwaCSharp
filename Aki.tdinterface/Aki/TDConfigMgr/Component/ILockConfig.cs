using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ILockConfig
{
	protected Aki.TDConfigMgr.Component.Fb.ILockConfig? FbInstance;

	protected ILockConfig_SetValue? PocoInterface;

	public virtual bool IsInitLock
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsInitLock;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsInitLock;
		}
		set
		{
			GetOrCreatePoco().IsInitLock = value;
		}
	}

	public virtual ELockType? LockType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LockType;
			}
			return PocoInterface?.LockType;
		}
		set
		{
			GetOrCreatePoco().LockType = value;
		}
	}

	private ILockConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ILockConfig_SetValue());
	}

	public static ILockConfig Create(Aki.TDConfigMgr.Component.Fb.ILockConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILockConfig
		{
			FbInstance = instance
		};
	}

	public static ILockConfig CreateFromSetValue(ILockConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILockConfig
		{
			PocoInterface = value
		};
	}

	public ILockConfig_SetValue ToSetValue()
	{
		return new ILockConfig_SetValue
		{
			IsInitLock = IsInitLock,
			LockType = LockType
		};
	}
}
