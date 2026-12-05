using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISolarSchoolTime
{
	protected Aki.TDConfigMgr.Action.Fb.ISolarSchoolTime? FbInstance;

	protected ISolarSchoolTime_SetValue? PocoInterface;

	private IVisualNovelDate _DateCache;

	private bool _DateInited;

	public virtual IVisualNovelDate? Date
	{
		get
		{
			if (_DateInited)
			{
				return _DateCache;
			}
			_DateInited = true;
			if (FbInstance != null)
			{
				_DateCache = IVisualNovelDate.Create(FbInstance.Date);
			}
			else
			{
				_DateCache = PocoInterface?.Date;
			}
			return _DateCache;
		}
		set
		{
			GetOrCreatePoco().Date = value;
			_DateInited = false;
		}
	}

	public virtual int PeriodId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PeriodId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.PeriodId;
		}
		set
		{
			GetOrCreatePoco().PeriodId = value;
		}
	}

	private ISolarSchoolTime_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISolarSchoolTime 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISolarSchoolTime_SetValue());
	}

	public static ISolarSchoolTime Create(Aki.TDConfigMgr.Action.Fb.ISolarSchoolTime? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISolarSchoolTime
		{
			FbInstance = instance
		};
	}

	public static ISolarSchoolTime CreateFromSetValue(ISolarSchoolTime_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISolarSchoolTime
		{
			PocoInterface = value
		};
	}

	public ISolarSchoolTime_SetValue ToSetValue()
	{
		return new ISolarSchoolTime_SetValue
		{
			Date = Date,
			PeriodId = PeriodId
		};
	}
}
