using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class INpcLookAtConfig
{
	protected Aki.TDConfigMgr.Action.Fb.INpcLookAtConfig? FbInstance;

	protected INpcLookAtConfig_SetValue? PocoInterface;

	public virtual INpcLookAtTypeBase Target
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Target;
			}
			return PocoInterface?.Target;
		}
		set
		{
			GetOrCreatePoco().Target = value;
		}
	}

	public virtual bool? IsKeepOverAngle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsKeepOverAngle;
			}
			return PocoInterface?.IsKeepOverAngle;
		}
		set
		{
			GetOrCreatePoco().IsKeepOverAngle = value;
		}
	}

	public virtual float MaxDistance
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxDistance;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.MaxDistance;
		}
		set
		{
			GetOrCreatePoco().MaxDistance = value;
		}
	}

	public virtual float MaxAngle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxAngle;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.MaxAngle;
		}
		set
		{
			GetOrCreatePoco().MaxAngle = value;
		}
	}

	private INpcLookAtConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcLookAtConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcLookAtConfig_SetValue());
	}

	public static INpcLookAtConfig Create(Aki.TDConfigMgr.Action.Fb.INpcLookAtConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcLookAtConfig
		{
			FbInstance = instance
		};
	}

	public static INpcLookAtConfig CreateFromSetValue(INpcLookAtConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcLookAtConfig
		{
			PocoInterface = value
		};
	}

	public INpcLookAtConfig_SetValue ToSetValue()
	{
		return new INpcLookAtConfig_SetValue
		{
			Target = Target,
			IsKeepOverAngle = IsKeepOverAngle,
			MaxDistance = MaxDistance,
			MaxAngle = MaxAngle
		};
	}
}
