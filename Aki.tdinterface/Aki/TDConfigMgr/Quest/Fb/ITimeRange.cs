using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITimeRange
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITimeRange Instance;

	private IDateTime? _StartTimeCache;

	private bool _StartTimeInited;

	private IDateTime? _EndTimeCache;

	private bool _EndTimeInited;

	public virtual IDateTime StartTime
	{
		get
		{
			if (_StartTimeInited)
			{
				return _StartTimeCache;
			}
			_StartTimeInited = true;
			_StartTimeCache = IDateTime.Create(Instance.StartTime);
			return _StartTimeCache;
		}
	}

	public virtual IDateTime EndTime
	{
		get
		{
			if (_EndTimeInited)
			{
				return _EndTimeCache;
			}
			_EndTimeInited = true;
			_EndTimeCache = IDateTime.Create(Instance.EndTime);
			return _EndTimeCache;
		}
	}

	public static ITimeRange Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITimeRange? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITimeRange
		{
			Instance = instance.Value
		};
	}
}
