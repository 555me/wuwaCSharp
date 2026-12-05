using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class InhaledItemComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.InhaledItemComponent? FbInstance;

	protected new InhaledItemComponent_SetValue? PocoInterface;

	private IInhaledPerformance _InhaledPerformanceCache;

	private bool _InhaledPerformanceInited;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual int InhaledStrength
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InhaledStrength;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.InhaledStrength;
		}
		set
		{
			GetOrCreatePoco().InhaledStrength = value;
		}
	}

	public virtual int? InhaledInterruptionRecoveryTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InhaledInterruptionRecoveryTime;
			}
			return PocoInterface?.InhaledInterruptionRecoveryTime;
		}
		set
		{
			GetOrCreatePoco().InhaledInterruptionRecoveryTime = value;
		}
	}

	public virtual IInhaledPerformance InhaledPerformance
	{
		get
		{
			if (_InhaledPerformanceInited)
			{
				return _InhaledPerformanceCache;
			}
			_InhaledPerformanceInited = true;
			if (FbInstance != null)
			{
				_InhaledPerformanceCache = IInhaledPerformance.Create(FbInstance.InhaledPerformance);
			}
			else
			{
				_InhaledPerformanceCache = PocoInterface?.InhaledPerformance;
			}
			return _InhaledPerformanceCache;
		}
		set
		{
			GetOrCreatePoco().InhaledPerformance = value;
			_InhaledPerformanceInited = false;
		}
	}

	public virtual IInhaledPerResultType InhaledPerResult
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InhaledPerResult;
			}
			return PocoInterface?.InhaledPerResult;
		}
		set
		{
			GetOrCreatePoco().InhaledPerResult = value;
		}
	}

	private InhaledItemComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("InhaledItemComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new InhaledItemComponent_SetValue());
	}

	public static InhaledItemComponent Create(Aki.TDConfigMgr.Component.Fb.InhaledItemComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new InhaledItemComponent
		{
			FbInstance = instance
		};
	}

	public static InhaledItemComponent CreateFromSetValue(InhaledItemComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new InhaledItemComponent
		{
			PocoInterface = value
		};
	}

	public new InhaledItemComponent_SetValue ToSetValue()
	{
		return new InhaledItemComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			InhaledStrength = InhaledStrength,
			InhaledInterruptionRecoveryTime = InhaledInterruptionRecoveryTime,
			InhaledPerformance = InhaledPerformance,
			InhaledPerResult = InhaledPerResult
		};
	}
}
