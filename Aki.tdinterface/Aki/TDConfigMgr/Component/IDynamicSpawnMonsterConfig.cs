using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IDynamicSpawnMonsterConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IDynamicSpawnMonsterConfig? FbInstance;

	protected IDynamicSpawnMonsterConfig_SetValue? PocoInterface;

	private ISpawnMonsterPreDependOnPreceding _PreConditionCache;

	private bool _PreConditionInited;

	private IRandomPoolChoose _MonsterChooseTypeCache;

	private bool _MonsterChooseTypeInited;

	private ISpawnMonsterPoint _PointChooseTypeCache;

	private bool _PointChooseTypeInited;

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

	public virtual float? Interval
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Interval;
			}
			return PocoInterface?.Interval;
		}
		set
		{
			GetOrCreatePoco().Interval = value;
		}
	}

	public virtual IRandomPoolChoose MonsterChooseType
	{
		get
		{
			if (_MonsterChooseTypeInited)
			{
				return _MonsterChooseTypeCache;
			}
			_MonsterChooseTypeInited = true;
			if (FbInstance != null)
			{
				_MonsterChooseTypeCache = IRandomPoolChoose.Create(FbInstance.MonsterChooseType);
			}
			else
			{
				_MonsterChooseTypeCache = PocoInterface?.MonsterChooseType;
			}
			return _MonsterChooseTypeCache;
		}
		set
		{
			GetOrCreatePoco().MonsterChooseType = value;
			_MonsterChooseTypeInited = false;
		}
	}

	public virtual ISpawnMonsterPoint PointChooseType
	{
		get
		{
			if (_PointChooseTypeInited)
			{
				return _PointChooseTypeCache;
			}
			_PointChooseTypeInited = true;
			if (FbInstance != null)
			{
				_PointChooseTypeCache = ISpawnMonsterPoint.Create(FbInstance.PointChooseType);
			}
			else
			{
				_PointChooseTypeCache = PocoInterface?.PointChooseType;
			}
			return _PointChooseTypeCache;
		}
		set
		{
			GetOrCreatePoco().PointChooseType = value;
			_PointChooseTypeInited = false;
		}
	}

	private IDynamicSpawnMonsterConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDynamicSpawnMonsterConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDynamicSpawnMonsterConfig_SetValue());
	}

	public static IDynamicSpawnMonsterConfig Create(Aki.TDConfigMgr.Component.Fb.IDynamicSpawnMonsterConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDynamicSpawnMonsterConfig
		{
			FbInstance = instance
		};
	}

	public static IDynamicSpawnMonsterConfig CreateFromSetValue(IDynamicSpawnMonsterConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDynamicSpawnMonsterConfig
		{
			PocoInterface = value
		};
	}

	public IDynamicSpawnMonsterConfig_SetValue ToSetValue()
	{
		return new IDynamicSpawnMonsterConfig_SetValue
		{
			Id = Id,
			DelayTime = DelayTime,
			CompleteCondition = CompleteCondition,
			PreCondition = PreCondition,
			Interval = Interval,
			MonsterChooseType = MonsterChooseType,
			PointChooseType = PointChooseType
		};
	}
}
