using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IHookLockScreenDetectTypeFullScreen : IHookLockScreenDetectTypeBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IHookLockScreenDetectTypeFullScreen? FbInstance;

	protected new IHookLockScreenDetectTypeFullScreen_SetValue? PocoInterface;

	public override EHookLockScreenDetectType Type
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

	private IHookLockScreenDetectTypeFullScreen_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHookLockScreenDetectTypeFullScreen 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHookLockScreenDetectTypeFullScreen_SetValue());
	}

	public static IHookLockScreenDetectTypeFullScreen Create(Aki.TDConfigMgr.Component.Fb.IHookLockScreenDetectTypeFullScreen? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHookLockScreenDetectTypeFullScreen
		{
			FbInstance = instance
		};
	}

	public static IHookLockScreenDetectTypeFullScreen CreateFromSetValue(IHookLockScreenDetectTypeFullScreen_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHookLockScreenDetectTypeFullScreen
		{
			PocoInterface = value
		};
	}

	public new IHookLockScreenDetectTypeFullScreen_SetValue ToSetValue()
	{
		return new IHookLockScreenDetectTypeFullScreen_SetValue
		{
			Type = Type
		};
	}
}
