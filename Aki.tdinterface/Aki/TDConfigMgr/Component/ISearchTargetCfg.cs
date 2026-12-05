using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISearchTargetCfg
{
	protected Aki.TDConfigMgr.Component.Fb.ISearchTargetCfg? FbInstance;

	protected ISearchTargetCfg_SetValue? PocoInterface;

	private List<IEntityAngleWeight> _AngleWeightCache;

	private bool _AngleWeightInited;

	private List<IEntityCategoryWeight> _LockConditionsCache;

	private bool _LockConditionsInited;

	public virtual List<IEntityAngleWeight> AngleWeight
	{
		get
		{
			if (_AngleWeightInited)
			{
				return _AngleWeightCache;
			}
			_AngleWeightInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IEntityAngleWeight> angleWeight = FbInstance.AngleWeight;
				if (angleWeight != null)
				{
					_AngleWeightCache = new List<IEntityAngleWeight>(angleWeight.Count);
					for (int i = 0; i < angleWeight.Count; i++)
					{
						_AngleWeightCache.Add(IEntityAngleWeight.Create(angleWeight[i]));
					}
				}
			}
			else
			{
				_AngleWeightCache = PocoInterface?.AngleWeight;
			}
			return _AngleWeightCache;
		}
		set
		{
			GetOrCreatePoco().AngleWeight = value;
			_AngleWeightInited = false;
		}
	}

	public virtual List<IEntityCategoryWeight> LockConditions
	{
		get
		{
			if (_LockConditionsInited)
			{
				return _LockConditionsCache;
			}
			_LockConditionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IEntityCategoryWeight> lockConditions = FbInstance.LockConditions;
				if (lockConditions != null)
				{
					_LockConditionsCache = new List<IEntityCategoryWeight>(lockConditions.Count);
					for (int i = 0; i < lockConditions.Count; i++)
					{
						_LockConditionsCache.Add(IEntityCategoryWeight.Create(lockConditions[i]));
					}
				}
			}
			else
			{
				_LockConditionsCache = PocoInterface?.LockConditions;
			}
			return _LockConditionsCache;
		}
		set
		{
			GetOrCreatePoco().LockConditions = value;
			_LockConditionsInited = false;
		}
	}

	public virtual bool? IgnoreDistanceWeight
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IgnoreDistanceWeight;
			}
			return PocoInterface?.IgnoreDistanceWeight;
		}
		set
		{
			GetOrCreatePoco().IgnoreDistanceWeight = value;
		}
	}

	private ISearchTargetCfg_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISearchTargetCfg 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISearchTargetCfg_SetValue());
	}

	public static ISearchTargetCfg Create(Aki.TDConfigMgr.Component.Fb.ISearchTargetCfg? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISearchTargetCfg
		{
			FbInstance = instance
		};
	}

	public static ISearchTargetCfg CreateFromSetValue(ISearchTargetCfg_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISearchTargetCfg
		{
			PocoInterface = value
		};
	}

	public ISearchTargetCfg_SetValue ToSetValue()
	{
		return new ISearchTargetCfg_SetValue
		{
			AngleWeight = AngleWeight,
			LockConditions = LockConditions,
			IgnoreDistanceWeight = IgnoreDistanceWeight
		};
	}
}
