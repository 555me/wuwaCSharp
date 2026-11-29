using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISpawnMonsterConfig
{
	protected Aki.TDConfigMgr.Component.Fb.ISpawnMonsterConfig? FbInstance;

	protected ISpawnMonsterConfig_SetValue? PocoInterface;

	private ISpawnMonsterPreDependOnPreceding _PreConditionCache;

	private bool _PreConditionInited;

	public virtual int Id
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Id;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Id;
		}
		set
		{
			GetOrCreatePoco().Id = value;
		}
	}

	public virtual float DelayTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DelayTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.DelayTime;
		}
		set
		{
			GetOrCreatePoco().DelayTime = value;
		}
	}

	public virtual List<int>? TargetsToAwake
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetsToAwake;
			}
			return PocoInterface?.TargetsToAwake;
		}
		set
		{
			GetOrCreatePoco().TargetsToAwake = value;
		}
	}

	public virtual ISpawnMonsterCompleteCondition CompleteCondition
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CompleteCondition;
			}
			return PocoInterface?.CompleteCondition;
		}
		set
		{
			GetOrCreatePoco().CompleteCondition = value;
		}
	}

	public virtual ISpawnMonsterPreDependOnPreceding PreCondition
	{
		get
		{
			if (_PreConditionInited)
			{
				return _PreConditionCache;
			}
			_PreConditionInited = true;
			if (FbInstance != null)
			{
				_PreConditionCache = ISpawnMonsterPreDependOnPreceding.Create(FbInstance.PreCondition);
			}
			else
			{
				_PreConditionCache = PocoInterface?.PreCondition;
			}
			return _PreConditionCache;
		}
		set
		{
			GetOrCreatePoco().PreCondition = value;
			_PreConditionInited = false;
		}
	}

	private ISpawnMonsterConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISpawnMonsterConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISpawnMonsterConfig_SetValue());
	}

	public static ISpawnMonsterConfig Create(Aki.TDConfigMgr.Component.Fb.ISpawnMonsterConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISpawnMonsterConfig
		{
			FbInstance = instance
		};
	}

	public static ISpawnMonsterConfig CreateFromSetValue(ISpawnMonsterConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISpawnMonsterConfig
		{
			PocoInterface = value
		};
	}

	public ISpawnMonsterConfig_SetValue ToSetValue()
	{
		return new ISpawnMonsterConfig_SetValue
		{
			Id = Id,
			DelayTime = DelayTime,
			TargetsToAwake = TargetsToAwake,
			CompleteCondition = CompleteCondition,
			PreCondition = PreCondition
		};
	}
}
