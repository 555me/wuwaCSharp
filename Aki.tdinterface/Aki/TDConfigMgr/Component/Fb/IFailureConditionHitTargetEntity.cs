using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IFailureConditionHitTargetEntity : ITargetGearGroupFailureCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IFailureConditionHitTargetEntity Instance;

	private List<int> _EntityIdsCache;

	private bool _EntityIdsInited;

	public override ETargetGearGroupFailureCondition Type => (ETargetGearGroupFailureCondition)Instance.Type;

	public virtual List<int> EntityIds
	{
		get
		{
			if (_EntityIdsInited)
			{
				return _EntityIdsCache;
			}
			_EntityIdsInited = true;
			int entityIdsLength = Instance.EntityIdsLength;
			_EntityIdsCache = new List<int>(entityIdsLength);
			for (int i = 0; i < entityIdsLength; i++)
			{
				_EntityIdsCache.Add(Instance.EntityIds(i));
			}
			return _EntityIdsCache;
		}
	}

	public static IFailureConditionHitTargetEntity Create(Aki.UniverseEditor.Interface.Fbs.Component.IFailureConditionHitTargetEntity? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFailureConditionHitTargetEntity
		{
			Instance = instance.Value
		};
	}
}
