using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITimeRange
{
	protected Aki.TDConfigMgr.Quest.Fb.ITimeRange? FbInstance;

	protected ITimeRange_SetValue? PocoInterface;

	private IDateTime _StartTimeCache;

	private bool _StartTimeInited;

	private IDateTime _EndTimeCache;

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
			if (FbInstance != null)
			{
				_StartTimeCache = IDateTime.Create(FbInstance.StartTime);
			}
			else
			{
				_StartTimeCache = PocoInterface?.StartTime;
			}
			return _StartTimeCache;
		}
		set
		{
			GetOrCreatePoco().StartTime = value;
			_StartTimeInited = false;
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
			if (FbInstance != null)
			{
				_EndTimeCache = IDateTime.Create(FbInstance.EndTime);
			}
			else
			{
				_EndTimeCache = PocoInterface?.EndTime;
			}
			return _EndTimeCache;
		}
		set
		{
			GetOrCreatePoco().EndTime = value;
			_EndTimeInited = false;
		}
	}

	private ITimeRange_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITimeRange 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITimeRange_SetValue());
	}

	public static ITimeRange Create(Aki.TDConfigMgr.Quest.Fb.ITimeRange? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITimeRange
		{
			FbInstance = instance
		};
	}

	public static ITimeRange CreateFromSetValue(ITimeRange_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITimeRange
		{
			PocoInterface = value
		};
	}

	public ITimeRange_SetValue ToSetValue()
	{
		return new ITimeRange_SetValue
		{
			StartTime = StartTime,
			EndTime = EndTime
		};
	}
}
