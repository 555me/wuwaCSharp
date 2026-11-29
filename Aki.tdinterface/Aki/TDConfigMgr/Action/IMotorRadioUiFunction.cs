using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMotorRadioUiFunction : EnableFunction
{
	protected new Aki.TDConfigMgr.Action.Fb.IMotorRadioUiFunction? FbInstance;

	protected new IMotorRadioUiFunction_SetValue? PocoInterface;

	public override EEnableFunctionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EEnableFunctionType.TeleportDungeon;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual IMotorRadioOperationRestriction DisplayMode
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DisplayMode;
			}
			return PocoInterface?.DisplayMode;
		}
		set
		{
			GetOrCreatePoco().DisplayMode = value;
		}
	}

	private IMotorRadioUiFunction_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMotorRadioUiFunction 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMotorRadioUiFunction_SetValue());
	}

	public static IMotorRadioUiFunction Create(Aki.TDConfigMgr.Action.Fb.IMotorRadioUiFunction? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMotorRadioUiFunction
		{
			FbInstance = instance
		};
	}

	public static IMotorRadioUiFunction CreateFromSetValue(IMotorRadioUiFunction_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMotorRadioUiFunction
		{
			PocoInterface = value
		};
	}

	public new IMotorRadioUiFunction_SetValue ToSetValue()
	{
		return new IMotorRadioUiFunction_SetValue
		{
			Type = Type,
			DisplayMode = DisplayMode
		};
	}
}
