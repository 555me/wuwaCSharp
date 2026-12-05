using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IInhalationConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IInhalationConfig Instance;

	private IInhalationMatching? _InhalationMatchingCache;

	private bool _InhalationMatchingInited;

	private Aki.TDConfigMgr.Component.IInhalationPerformanceType _InhalationPerformanceCache;

	private bool _InhalationPerformanceInited;

	public virtual IInhalationMatching InhalationMatching
	{
		get
		{
			if (_InhalationMatchingInited)
			{
				return _InhalationMatchingCache;
			}
			_InhalationMatchingInited = true;
			_InhalationMatchingCache = IInhalationMatching.Create(Instance.InhalationMatching);
			return _InhalationMatchingCache;
		}
	}

	public virtual Aki.TDConfigMgr.Component.IInhalationPerformanceType InhalationPerformance
	{
		get
		{
			if (_InhalationPerformanceInited)
			{
				return _InhalationPerformanceCache;
			}
			_InhalationPerformanceInited = true;
			_InhalationPerformanceCache = ComponentReadHelper.ReadIInhalationConfig_InhalationPerformance(Instance);
			return _InhalationPerformanceCache;
		}
	}

	public static IInhalationConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IInhalationConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInhalationConfig
		{
			Instance = instance.Value
		};
	}
}
