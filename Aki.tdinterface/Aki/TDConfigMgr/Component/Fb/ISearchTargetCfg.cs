using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISearchTargetCfg
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISearchTargetCfg Instance;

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
			int angleWeightLength = Instance.AngleWeightLength;
			_AngleWeightCache = new List<IEntityAngleWeight>(angleWeightLength);
			for (int i = 0; i < angleWeightLength; i++)
			{
				_AngleWeightCache.Add(IEntityAngleWeight.Create(Instance.AngleWeight(i)));
			}
			return _AngleWeightCache;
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
			int lockConditionsLength = Instance.LockConditionsLength;
			_LockConditionsCache = new List<IEntityCategoryWeight>(lockConditionsLength);
			for (int i = 0; i < lockConditionsLength; i++)
			{
				_LockConditionsCache.Add(IEntityCategoryWeight.Create(Instance.LockConditions(i)));
			}
			return _LockConditionsCache;
		}
	}

	public virtual bool? IgnoreDistanceWeight
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IgnoreDistanceWeight;
		}
	}

	public static ISearchTargetCfg Create(Aki.UniverseEditor.Interface.Fbs.Component.ISearchTargetCfg? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISearchTargetCfg
		{
			Instance = instance.Value
		};
	}
}
