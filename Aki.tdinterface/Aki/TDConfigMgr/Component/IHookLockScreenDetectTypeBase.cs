using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IHookLockScreenDetectTypeBase
{
	protected Aki.TDConfigMgr.Component.Fb.IHookLockScreenDetectTypeBase? FbInstance;

	protected IHookLockScreenDetectTypeBase_SetValue? PocoInterface;

	public virtual EHookLockScreenDetectType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EHookLockScreenDetectType.CentralEllipse;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IHookLockScreenDetectTypeBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHookLockScreenDetectTypeBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHookLockScreenDetectTypeBase_SetValue());
	}

	public static IHookLockScreenDetectTypeBase Create(Aki.TDConfigMgr.Component.Fb.IHookLockScreenDetectTypeBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHookLockScreenDetectTypeBase
		{
			FbInstance = instance
		};
	}

	public static IHookLockScreenDetectTypeBase CreateFromSetValue(IHookLockScreenDetectTypeBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHookLockScreenDetectTypeBase
		{
			PocoInterface = value
		};
	}

	public IHookLockScreenDetectTypeBase_SetValue ToSetValue()
	{
		return new IHookLockScreenDetectTypeBase_SetValue
		{
			Type = Type
		};
	}
}
