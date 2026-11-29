using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IKillMonster
{
	protected Aki.TDConfigMgr.Quest.Fb.IKillMonster? FbInstance;

	protected IKillMonster_SetValue? PocoInterface;

	private List<IKillSingleMonster>? _SpecialTimeCache;

	private bool _SpecialTimeInited;

	public virtual int NormalAddTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.NormalAddTime;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.NormalAddTime;
		}
		set
		{
			GetOrCreatePoco().NormalAddTime = value;
		}
	}

	public virtual List<IKillSingleMonster>? SpecialTime
	{
		get
		{
			if (_SpecialTimeInited)
			{
				return _SpecialTimeCache;
			}
			_SpecialTimeInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Quest.Fb.IKillSingleMonster> specialTime = FbInstance.SpecialTime;
				if (specialTime != null)
				{
					_SpecialTimeCache = new List<IKillSingleMonster>(specialTime.Count);
					for (int i = 0; i < specialTime.Count; i++)
					{
						_SpecialTimeCache.Add(IKillSingleMonster.Create(specialTime[i]));
					}
				}
			}
			else
			{
				_SpecialTimeCache = PocoInterface?.SpecialTime;
			}
			return _SpecialTimeCache;
		}
		set
		{
			GetOrCreatePoco().SpecialTime = value;
			_SpecialTimeInited = false;
		}
	}

	private IKillMonster_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IKillMonster 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IKillMonster_SetValue());
	}

	public static IKillMonster Create(Aki.TDConfigMgr.Quest.Fb.IKillMonster? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IKillMonster
		{
			FbInstance = instance
		};
	}

	public static IKillMonster CreateFromSetValue(IKillMonster_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IKillMonster
		{
			PocoInterface = value
		};
	}

	public IKillMonster_SetValue ToSetValue()
	{
		return new IKillMonster_SetValue
		{
			NormalAddTime = NormalAddTime,
			SpecialTime = SpecialTime
		};
	}
}
