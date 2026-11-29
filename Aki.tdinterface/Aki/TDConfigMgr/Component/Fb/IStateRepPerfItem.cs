using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IStateRepPerfItem
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IStateRepPerfItem Instance;

	private Aki.TDConfigMgr.Component.IStateRepPerfBase _ReplacePerformanceCache;

	private bool _ReplacePerformanceInited;

	public virtual string StateTag => Instance.StateTag;

	public virtual Aki.TDConfigMgr.Component.IStateRepPerfBase ReplacePerformance
	{
		get
		{
			if (_ReplacePerformanceInited)
			{
				return _ReplacePerformanceCache;
			}
			_ReplacePerformanceInited = true;
			_ReplacePerformanceCache = ComponentReadHelper.ReadIStateRepPerfItem_ReplacePerformance(Instance);
			return _ReplacePerformanceCache;
		}
	}

	public static IStateRepPerfItem Create(Aki.UniverseEditor.Interface.Fbs.Component.IStateRepPerfItem? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IStateRepPerfItem
		{
			Instance = instance.Value
		};
	}
}
