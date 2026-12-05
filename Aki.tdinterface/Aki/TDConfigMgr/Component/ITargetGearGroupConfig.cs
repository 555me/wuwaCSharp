using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ITargetGearGroupConfig
{
	protected Aki.TDConfigMgr.Component.Fb.ITargetGearGroupConfig? FbInstance;

	protected ITargetGearGroupConfig_SetValue? PocoInterface;

	private List<ICheckGearHit>? _CheckGearsCache;

	private bool _CheckGearsInited;

	public virtual List<int> Entitys
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Entitys;
			}
			return PocoInterface?.Entitys;
		}
		set
		{
			GetOrCreatePoco().Entitys = value;
		}
	}

	public virtual ITargetGearGroupSuccessContdion SuccessCondition
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SuccessCondition;
			}
			return PocoInterface?.SuccessCondition;
		}
		set
		{
			GetOrCreatePoco().SuccessCondition = value;
		}
	}

	public virtual List<ITargetGearGroupFailureCondition> FailureConditions
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FailureConditions;
			}
			return PocoInterface?.FailureConditions;
		}
		set
		{
			GetOrCreatePoco().FailureConditions = value;
		}
	}

	public virtual List<ICheckGearHit>? CheckGears
	{
		get
		{
			if (_CheckGearsInited)
			{
				return _CheckGearsCache;
			}
			_CheckGearsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.ICheckGearHit> checkGears = FbInstance.CheckGears;
				if (checkGears != null)
				{
					_CheckGearsCache = new List<ICheckGearHit>(checkGears.Count);
					for (int i = 0; i < checkGears.Count; i++)
					{
						_CheckGearsCache.Add(ICheckGearHit.Create(checkGears[i]));
					}
				}
			}
			else
			{
				_CheckGearsCache = PocoInterface?.CheckGears;
			}
			return _CheckGearsCache;
		}
		set
		{
			GetOrCreatePoco().CheckGears = value;
			_CheckGearsInited = false;
		}
	}

	public virtual IGroupFinishConfig? FinishConfig
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FinishConfig;
			}
			return PocoInterface?.FinishConfig;
		}
		set
		{
			GetOrCreatePoco().FinishConfig = value;
		}
	}

	private ITargetGearGroupConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITargetGearGroupConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITargetGearGroupConfig_SetValue());
	}

	public static ITargetGearGroupConfig Create(Aki.TDConfigMgr.Component.Fb.ITargetGearGroupConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITargetGearGroupConfig
		{
			FbInstance = instance
		};
	}

	public static ITargetGearGroupConfig CreateFromSetValue(ITargetGearGroupConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITargetGearGroupConfig
		{
			PocoInterface = value
		};
	}

	public ITargetGearGroupConfig_SetValue ToSetValue()
	{
		return new ITargetGearGroupConfig_SetValue
		{
			Entitys = Entitys,
			SuccessCondition = SuccessCondition,
			FailureConditions = FailureConditions,
			CheckGears = CheckGears,
			FinishConfig = FinishConfig
		};
	}
}
