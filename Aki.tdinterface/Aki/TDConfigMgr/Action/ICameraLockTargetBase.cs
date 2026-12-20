using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICameraLockTargetBase
{
	protected Aki.TDConfigMgr.Action.Fb.ICameraLockTargetBase? FbInstance;

	protected ICameraLockTargetBase_SetValue? PocoInterface;

	public virtual ECameraLockTargetType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECameraLockTargetType.TargetPosition;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual bool? IsDisableSoftLock
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsDisableSoftLock;
			}
			return PocoInterface?.IsDisableSoftLock;
		}
		set
		{
			GetOrCreatePoco().IsDisableSoftLock = value;
		}
	}

	private ICameraLockTargetBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ICameraLockTargetBase_SetValue());
	}

	public static ICameraLockTargetBase Create(Aki.TDConfigMgr.Action.Fb.ICameraLockTargetBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICameraLockTargetBase
		{
			FbInstance = instance
		};
	}

	public static ICameraLockTargetBase CreateFromSetValue(ICameraLockTargetBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICameraLockTargetBase
		{
			PocoInterface = value
		};
	}

	public ICameraLockTargetBase_SetValue ToSetValue()
	{
		return new ICameraLockTargetBase_SetValue
		{
			Type = Type,
			IsDisableSoftLock = IsDisableSoftLock
		};
	}
}
