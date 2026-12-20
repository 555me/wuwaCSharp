using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVehicleExitPathMove : IVehicleControlType
{
	protected new Aki.TDConfigMgr.Action.Fb.IVehicleExitPathMove? FbInstance;

	protected new IVehicleExitPathMove_SetValue? PocoInterface;

	public override EVehicleControlType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EVehicleControlType.EnterPathMoving;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual ICloseSplineMovePattern? Pattern
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Pattern;
			}
			return PocoInterface?.Pattern;
		}
		set
		{
			GetOrCreatePoco().Pattern = value;
		}
	}

	private IVehicleExitPathMove_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IVehicleExitPathMove_SetValue());
	}

	public static IVehicleExitPathMove Create(Aki.TDConfigMgr.Action.Fb.IVehicleExitPathMove? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVehicleExitPathMove
		{
			FbInstance = instance
		};
	}

	public static IVehicleExitPathMove CreateFromSetValue(IVehicleExitPathMove_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVehicleExitPathMove
		{
			PocoInterface = value
		};
	}

	public new IVehicleExitPathMove_SetValue ToSetValue()
	{
		return new IVehicleExitPathMove_SetValue
		{
			Type = Type,
			Pattern = Pattern
		};
	}
}
