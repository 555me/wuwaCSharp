using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class PerformanceOptimizationComponent : IComponentBase
{
	private IPerformanceOptimizationComponent Instance;

	private List<Aki.TDConfigMgr.Component.IPerformanceOptimization> _PerformanceOptimizationListCache;

	private bool _PerformanceOptimizationListInited;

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

	public virtual List<Aki.TDConfigMgr.Component.IPerformanceOptimization> PerformanceOptimizationList
	{
		get
		{
			if (_PerformanceOptimizationListInited)
			{
				return _PerformanceOptimizationListCache;
			}
			_PerformanceOptimizationListInited = true;
			_PerformanceOptimizationListCache = ComponentReadHelper.ReadPerformanceOptimizationComponent_PerformanceOptimizationList(Instance);
			return _PerformanceOptimizationListCache;
		}
	}

	public static PerformanceOptimizationComponent Create(IPerformanceOptimizationComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new PerformanceOptimizationComponent
		{
			Instance = instance.Value
		};
	}
}
