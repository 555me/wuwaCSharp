using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IAccelerateSkiConfig : ISkiConfigType
{
	protected new Aki.TDConfigMgr.Action.Fb.IAccelerateSkiConfig? FbInstance;

	protected new IAccelerateSkiConfig_SetValue? PocoInterface;

	public override ESkiConfig Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESkiConfig.Open;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override ITargetEntityType Target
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

	public virtual int Duration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Duration;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Duration;
		}
		set
		{
			GetOrCreatePoco().Duration = value;
		}
	}

	public virtual int LimitSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LimitSpeed;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.LimitSpeed;
		}
		set
		{
			GetOrCreatePoco().LimitSpeed = value;
		}
	}

	public virtual int Acceleration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Acceleration;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Acceleration;
		}
		set
		{
			GetOrCreatePoco().Acceleration = value;
		}
	}

	public virtual int? InstantSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InstantSpeed;
			}
			return PocoInterface?.InstantSpeed;
		}
		set
		{
			GetOrCreatePoco().InstantSpeed = value;
		}
	}

	private IAccelerateSkiConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAccelerateSkiConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAccelerateSkiConfig_SetValue());
	}

	public static IAccelerateSkiConfig Create(Aki.TDConfigMgr.Action.Fb.IAccelerateSkiConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAccelerateSkiConfig
		{
			FbInstance = instance
		};
	}

	public static IAccelerateSkiConfig CreateFromSetValue(IAccelerateSkiConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAccelerateSkiConfig
		{
			PocoInterface = value
		};
	}

	public new IAccelerateSkiConfig_SetValue ToSetValue()
	{
		return new IAccelerateSkiConfig_SetValue
		{
			Type = Type,
			Target = Target,
			Duration = Duration,
			LimitSpeed = LimitSpeed,
			Acceleration = Acceleration,
			InstantSpeed = InstantSpeed
		};
	}
}
