using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class InhaledItemComponent : IComponentBase
{
	private IInhaledItemComponent Instance;

	private IInhaledPerformance? _InhaledPerformanceCache;

	private bool _InhaledPerformanceInited;

	private Aki.TDConfigMgr.Component.IInhaledPerResultType _InhaledPerResultCache;

	private bool _InhaledPerResultInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual int InhaledStrength => Instance.InhaledStrength;

	public virtual int? InhaledInterruptionRecoveryTime
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.InhaledInterruptionRecoveryTime;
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
			_InhaledPerformanceCache = IInhaledPerformance.Create(Instance.InhaledPerformance);
			return _InhaledPerformanceCache;
		}
	}

	public virtual Aki.TDConfigMgr.Component.IInhaledPerResultType InhaledPerResult
	{
		get
		{
			if (_InhaledPerResultInited)
			{
				return _InhaledPerResultCache;
			}
			_InhaledPerResultInited = true;
			_InhaledPerResultCache = ComponentReadHelper.ReadInhaledItemComponent_InhaledPerResult(Instance);
			return _InhaledPerResultCache;
		}
	}

	public static InhaledItemComponent Create(IInhaledItemComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new InhaledItemComponent
		{
			Instance = instance.Value
		};
	}
}
