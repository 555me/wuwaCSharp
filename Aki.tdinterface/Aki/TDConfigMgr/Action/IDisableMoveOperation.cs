using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IDisableMoveOperationConverter))]
public class IDisableMoveOperation : IMoveOperationType
{
	protected new Aki.TDConfigMgr.Action.Fb.IDisableMoveOperation? FbInstance;

	protected new IDisableMoveOperation_SetValue? PocoInterface;

	public override EMoveOperationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMoveOperationType.Enable;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual bool Forward
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Forward;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.Forward;
		}
		set
		{
			GetOrCreatePoco().Forward = value;
		}
	}

	public virtual bool Back
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Back;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.Back;
		}
		set
		{
			GetOrCreatePoco().Back = value;
		}
	}

	public virtual bool Left
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Left;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.Left;
		}
		set
		{
			GetOrCreatePoco().Left = value;
		}
	}

	public virtual bool Right
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Right;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.Right;
		}
		set
		{
			GetOrCreatePoco().Right = value;
		}
	}

	public virtual bool? ForceWalk
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ForceWalk;
			}
			return PocoInterface?.ForceWalk;
		}
		set
		{
			GetOrCreatePoco().ForceWalk = value;
		}
	}

	public virtual bool? ForceJog
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ForceJog;
			}
			return PocoInterface?.ForceJog;
		}
		set
		{
			GetOrCreatePoco().ForceJog = value;
		}
	}

	public virtual bool? ForbidSprint
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ForbidSprint;
			}
			return PocoInterface?.ForbidSprint;
		}
		set
		{
			GetOrCreatePoco().ForbidSprint = value;
		}
	}

	public virtual bool? ForbidAndDisableSprint
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ForbidAndDisableSprint;
			}
			return PocoInterface?.ForbidAndDisableSprint;
		}
		set
		{
			GetOrCreatePoco().ForbidAndDisableSprint = value;
		}
	}

	public virtual bool? ForbidAndDisableMotorcycleSprint
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ForbidAndDisableMotorcycleSprint;
			}
			return PocoInterface?.ForbidAndDisableMotorcycleSprint;
		}
		set
		{
			GetOrCreatePoco().ForbidAndDisableMotorcycleSprint = value;
		}
	}

	public virtual bool? DisableClimbAndStep
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DisableClimbAndStep;
			}
			return PocoInterface?.DisableClimbAndStep;
		}
		set
		{
			GetOrCreatePoco().DisableClimbAndStep = value;
		}
	}

	private IDisableMoveOperation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDisableMoveOperation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDisableMoveOperation_SetValue());
	}

	public static IDisableMoveOperation Create(Aki.TDConfigMgr.Action.Fb.IDisableMoveOperation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDisableMoveOperation
		{
			FbInstance = instance
		};
	}

	public static IDisableMoveOperation CreateFromSetValue(IDisableMoveOperation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDisableMoveOperation
		{
			PocoInterface = value
		};
	}

	public new IDisableMoveOperation_SetValue ToSetValue()
	{
		return new IDisableMoveOperation_SetValue
		{
			Type = Type,
			Forward = Forward,
			Back = Back,
			Left = Left,
			Right = Right,
			ForceWalk = ForceWalk,
			ForceJog = ForceJog,
			ForbidSprint = ForbidSprint,
			ForbidAndDisableSprint = ForbidAndDisableSprint,
			ForbidAndDisableMotorcycleSprint = ForbidAndDisableMotorcycleSprint,
			DisableClimbAndStep = DisableClimbAndStep
		};
	}
}
