using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IRandomNpcRule : IRefreshRule
{
	protected new Aki.TDConfigMgr.Component.Fb.IRandomNpcRule? FbInstance;

	protected new IRandomNpcRule_SetValue? PocoInterface;

	private List<IFixedDateTime> _DateTimeListCache;

	private bool _DateTimeListInited;

	private IProbabilityRefreshGroup _ProbabilityRefreshGroupCache;

	private bool _ProbabilityRefreshGroupInited;

	public override ERefreshRule Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ERefreshRule.CD;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<IFixedDateTime> DateTimeList
	{
		get
		{
			if (_DateTimeListInited)
			{
				return _DateTimeListCache;
			}
			_DateTimeListInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IFixedDateTime> dateTimeList = FbInstance.DateTimeList;
				if (dateTimeList != null)
				{
					_DateTimeListCache = new List<IFixedDateTime>(dateTimeList.Count);
					for (int i = 0; i < dateTimeList.Count; i++)
					{
						_DateTimeListCache.Add(IFixedDateTime.Create(dateTimeList[i]));
					}
				}
			}
			else
			{
				_DateTimeListCache = PocoInterface?.DateTimeList;
			}
			return _DateTimeListCache;
		}
		set
		{
			GetOrCreatePoco().DateTimeList = value;
			_DateTimeListInited = false;
		}
	}

	public virtual IProbabilityRefreshGroup ProbabilityRefreshGroup
	{
		get
		{
			if (_ProbabilityRefreshGroupInited)
			{
				return _ProbabilityRefreshGroupCache;
			}
			_ProbabilityRefreshGroupInited = true;
			if (FbInstance != null)
			{
				_ProbabilityRefreshGroupCache = IProbabilityRefreshGroup.Create(FbInstance.ProbabilityRefreshGroup);
			}
			else
			{
				_ProbabilityRefreshGroupCache = PocoInterface?.ProbabilityRefreshGroup;
			}
			return _ProbabilityRefreshGroupCache;
		}
		set
		{
			GetOrCreatePoco().ProbabilityRefreshGroup = value;
			_ProbabilityRefreshGroupInited = false;
		}
	}

	private IRandomNpcRule_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRandomNpcRule 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRandomNpcRule_SetValue());
	}

	public static IRandomNpcRule Create(Aki.TDConfigMgr.Component.Fb.IRandomNpcRule? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRandomNpcRule
		{
			FbInstance = instance
		};
	}

	public static IRandomNpcRule CreateFromSetValue(IRandomNpcRule_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRandomNpcRule
		{
			PocoInterface = value
		};
	}

	public new IRandomNpcRule_SetValue ToSetValue()
	{
		return new IRandomNpcRule_SetValue
		{
			Type = Type,
			DateTimeList = DateTimeList,
			ProbabilityRefreshGroup = ProbabilityRefreshGroup
		};
	}
}
