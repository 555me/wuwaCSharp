using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ITimedStrikeDevice : IProgressBarControl
{
	protected new Aki.TDConfigMgr.Component.Fb.ITimedStrikeDevice? FbInstance;

	protected new ITimedStrikeDevice_SetValue? PocoInterface;

	public override EProgressBarControlType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EProgressBarControlType.CaptureStrategicPoint;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override int MaxValue
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxValue;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.MaxValue;
		}
		set
		{
			GetOrCreatePoco().MaxValue = value;
		}
	}

	public override int InitValue
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InitValue;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.InitValue;
		}
		set
		{
			GetOrCreatePoco().InitValue = value;
		}
	}

	public override int? ProgressPerformanceAttribute
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ProgressPerformanceAttribute;
			}
			return PocoInterface?.ProgressPerformanceAttribute;
		}
		set
		{
			GetOrCreatePoco().ProgressPerformanceAttribute = value;
		}
	}

	public virtual int AddValue
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AddValue;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.AddValue;
		}
		set
		{
			GetOrCreatePoco().AddValue = value;
		}
	}

	public virtual int Timeout
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Timeout;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Timeout;
		}
		set
		{
			GetOrCreatePoco().Timeout = value;
		}
	}

	public virtual int FallbackValue
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FallbackValue;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.FallbackValue;
		}
		set
		{
			GetOrCreatePoco().FallbackValue = value;
		}
	}

	public virtual int FallbackInterval
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FallbackInterval;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.FallbackInterval;
		}
		set
		{
			GetOrCreatePoco().FallbackInterval = value;
		}
	}

	public virtual int? ZeroValuePerformanceAttribute
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ZeroValuePerformanceAttribute;
			}
			return PocoInterface?.ZeroValuePerformanceAttribute;
		}
		set
		{
			GetOrCreatePoco().ZeroValuePerformanceAttribute = value;
		}
	}

	public virtual int? AscendPerformanceAttribute
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AscendPerformanceAttribute;
			}
			return PocoInterface?.AscendPerformanceAttribute;
		}
		set
		{
			GetOrCreatePoco().AscendPerformanceAttribute = value;
		}
	}

	public virtual int? DescendPerformanceAttribute
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DescendPerformanceAttribute;
			}
			return PocoInterface?.DescendPerformanceAttribute;
		}
		set
		{
			GetOrCreatePoco().DescendPerformanceAttribute = value;
		}
	}

	private ITimedStrikeDevice_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITimedStrikeDevice 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITimedStrikeDevice_SetValue());
	}

	public static ITimedStrikeDevice Create(Aki.TDConfigMgr.Component.Fb.ITimedStrikeDevice? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITimedStrikeDevice
		{
			FbInstance = instance
		};
	}

	public static ITimedStrikeDevice CreateFromSetValue(ITimedStrikeDevice_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITimedStrikeDevice
		{
			PocoInterface = value
		};
	}

	public new ITimedStrikeDevice_SetValue ToSetValue()
	{
		return new ITimedStrikeDevice_SetValue
		{
			Type = Type,
			MaxValue = MaxValue,
			InitValue = InitValue,
			ProgressPerformanceAttribute = ProgressPerformanceAttribute,
			AddValue = AddValue,
			Timeout = Timeout,
			FallbackValue = FallbackValue,
			FallbackInterval = FallbackInterval,
			ZeroValuePerformanceAttribute = ZeroValuePerformanceAttribute,
			AscendPerformanceAttribute = AscendPerformanceAttribute,
			DescendPerformanceAttribute = DescendPerformanceAttribute
		};
	}
}
