using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPositionDrivenMoveDriveMode : ISplineMoveDriveMode
{
	protected new Aki.TDConfigMgr.Action.Fb.IPositionDrivenMoveDriveMode? FbInstance;

	protected new IPositionDrivenMoveDriveMode_SetValue? PocoInterface;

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

	public virtual bool? IsFixedPitch
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsFixedPitch;
			}
			return PocoInterface?.IsFixedPitch;
		}
		set
		{
			GetOrCreatePoco().IsFixedPitch = value;
		}
	}

	private IPositionDrivenMoveDriveMode_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPositionDrivenMoveDriveMode 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPositionDrivenMoveDriveMode_SetValue());
	}

	public static IPositionDrivenMoveDriveMode Create(Aki.TDConfigMgr.Action.Fb.IPositionDrivenMoveDriveMode? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPositionDrivenMoveDriveMode
		{
			FbInstance = instance
		};
	}

	public static IPositionDrivenMoveDriveMode CreateFromSetValue(IPositionDrivenMoveDriveMode_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPositionDrivenMoveDriveMode
		{
			PocoInterface = value
		};
	}

	public new IPositionDrivenMoveDriveMode_SetValue ToSetValue()
	{
		return new IPositionDrivenMoveDriveMode_SetValue
		{
			Type = Type,
			IsFixedPitch = IsFixedPitch
		};
	}
}
