using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IInputDrivenMoveDriveMode : ISplineMoveDriveMode
{
	protected new Aki.TDConfigMgr.Action.Fb.IInputDrivenMoveDriveMode? FbInstance;

	protected new IInputDrivenMoveDriveMode_SetValue? PocoInterface;

	public override ESplineMoveDriveMode Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESplineMoveDriveMode.InputDriven;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IInputDrivenMoveDriveMode_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInputDrivenMoveDriveMode 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInputDrivenMoveDriveMode_SetValue());
	}

	public static IInputDrivenMoveDriveMode Create(Aki.TDConfigMgr.Action.Fb.IInputDrivenMoveDriveMode? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInputDrivenMoveDriveMode
		{
			FbInstance = instance
		};
	}

	public static IInputDrivenMoveDriveMode CreateFromSetValue(IInputDrivenMoveDriveMode_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInputDrivenMoveDriveMode
		{
			PocoInterface = value
		};
	}

	public new IInputDrivenMoveDriveMode_SetValue ToSetValue()
	{
		return new IInputDrivenMoveDriveMode_SetValue
		{
			Type = Type
		};
	}
}
