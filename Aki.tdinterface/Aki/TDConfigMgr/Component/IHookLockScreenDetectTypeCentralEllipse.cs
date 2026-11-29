using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IHookLockScreenDetectTypeCentralEllipse : IHookLockScreenDetectTypeBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IHookLockScreenDetectTypeCentralEllipse? FbInstance;

	protected new IHookLockScreenDetectTypeCentralEllipse_SetValue? PocoInterface;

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

	private IHookLockScreenDetectTypeCentralEllipse_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHookLockScreenDetectTypeCentralEllipse 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHookLockScreenDetectTypeCentralEllipse_SetValue());
	}

	public static IHookLockScreenDetectTypeCentralEllipse Create(Aki.TDConfigMgr.Component.Fb.IHookLockScreenDetectTypeCentralEllipse? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHookLockScreenDetectTypeCentralEllipse
		{
			FbInstance = instance
		};
	}

	public static IHookLockScreenDetectTypeCentralEllipse CreateFromSetValue(IHookLockScreenDetectTypeCentralEllipse_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHookLockScreenDetectTypeCentralEllipse
		{
			PocoInterface = value
		};
	}

	public new IHookLockScreenDetectTypeCentralEllipse_SetValue ToSetValue()
	{
		return new IHookLockScreenDetectTypeCentralEllipse_SetValue
		{
			Type = Type
		};
	}
}
