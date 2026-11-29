using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ITimeScheduleFixedIntervalRefresh : ITimeScheduleGenerateParams
{
	protected new Aki.TDConfigMgr.Component.Fb.ITimeScheduleFixedIntervalRefresh? FbInstance;

	protected new ITimeScheduleFixedIntervalRefresh_SetValue? PocoInterface;

	private ITimeScheduleRefreshInterval _RefreshIntervalCache;

	private bool _RefreshIntervalInited;

	private ITimeScheduleFixedPositions _RefreshPositionCache;

	private bool _RefreshPositionInited;

	public override ETimeScheduleGenerateType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETimeScheduleGenerateType.FixedIntervalRefresh;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual ITimeScheduleRefreshInterval RefreshInterval
	{
		get
		{
			if (_RefreshIntervalInited)
			{
				return _RefreshIntervalCache;
			}
			_RefreshIntervalInited = true;
			if (FbInstance != null)
			{
				_RefreshIntervalCache = ITimeScheduleRefreshInterval.Create(FbInstance.RefreshInterval);
			}
			else
			{
				_RefreshIntervalCache = PocoInterface?.RefreshInterval;
			}
			return _RefreshIntervalCache;
		}
		set
		{
			GetOrCreatePoco().RefreshInterval = value;
			_RefreshIntervalInited = false;
		}
	}

	public virtual int RefreshCount
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RefreshCount;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.RefreshCount;
		}
		set
		{
			GetOrCreatePoco().RefreshCount = value;
		}
	}

	public virtual ITimeScheduleFixedPositions RefreshPosition
	{
		get
		{
			if (_RefreshPositionInited)
			{
				return _RefreshPositionCache;
			}
			_RefreshPositionInited = true;
			if (FbInstance != null)
			{
				_RefreshPositionCache = ITimeScheduleFixedPositions.Create(FbInstance.RefreshPosition);
			}
			else
			{
				_RefreshPositionCache = PocoInterface?.RefreshPosition;
			}
			return _RefreshPositionCache;
		}
		set
		{
			GetOrCreatePoco().RefreshPosition = value;
			_RefreshPositionInited = false;
		}
	}

	private ITimeScheduleFixedIntervalRefresh_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITimeScheduleFixedIntervalRefresh 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITimeScheduleFixedIntervalRefresh_SetValue());
	}

	public static ITimeScheduleFixedIntervalRefresh Create(Aki.TDConfigMgr.Component.Fb.ITimeScheduleFixedIntervalRefresh? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITimeScheduleFixedIntervalRefresh
		{
			FbInstance = instance
		};
	}

	public static ITimeScheduleFixedIntervalRefresh CreateFromSetValue(ITimeScheduleFixedIntervalRefresh_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITimeScheduleFixedIntervalRefresh
		{
			PocoInterface = value
		};
	}

	public new ITimeScheduleFixedIntervalRefresh_SetValue ToSetValue()
	{
		return new ITimeScheduleFixedIntervalRefresh_SetValue
		{
			Type = Type,
			RefreshInterval = RefreshInterval,
			RefreshCount = RefreshCount,
			RefreshPosition = RefreshPosition
		};
	}
}
