using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ITimeScheduleFixedIntervalRefresh : ITimeScheduleGenerateParams
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ITimeScheduleFixedIntervalRefresh Instance;

	private ITimeScheduleRefreshInterval? _RefreshIntervalCache;

	private bool _RefreshIntervalInited;

	private ITimeScheduleFixedPositions? _RefreshPositionCache;

	private bool _RefreshPositionInited;

	public override ETimeScheduleGenerateType Type => (ETimeScheduleGenerateType)Instance.Type;

	public virtual ITimeScheduleRefreshInterval RefreshInterval
	{
		get
		{
			if (_RefreshIntervalInited)
			{
				return _RefreshIntervalCache;
			}
			_RefreshIntervalInited = true;
			_RefreshIntervalCache = ITimeScheduleRefreshInterval.Create(Instance.RefreshInterval);
			return _RefreshIntervalCache;
		}
	}

	public virtual int RefreshCount => Instance.RefreshCount;

	public virtual ITimeScheduleFixedPositions RefreshPosition
	{
		get
		{
			if (_RefreshPositionInited)
			{
				return _RefreshPositionCache;
			}
			_RefreshPositionInited = true;
			_RefreshPositionCache = ITimeScheduleFixedPositions.Create(Instance.RefreshPosition);
			return _RefreshPositionCache;
		}
	}

	public static ITimeScheduleFixedIntervalRefresh Create(Aki.UniverseEditor.Interface.Fbs.Component.ITimeScheduleFixedIntervalRefresh? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITimeScheduleFixedIntervalRefresh
		{
			Instance = instance.Value
		};
	}
}
