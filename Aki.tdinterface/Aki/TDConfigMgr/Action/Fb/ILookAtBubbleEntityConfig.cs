using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILookAtBubbleEntityConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILookAtBubbleEntityConfig Instance;

	private List<int> _RangeEntitiesCache;

	private bool _RangeEntitiesInited;

	private IEntityLookAtPerform? _EntityLookAtPerformCache;

	private bool _EntityLookAtPerformInited;

	public virtual int BubbleEntity => Instance.BubbleEntity;

	public virtual List<int> RangeEntities
	{
		get
		{
			if (_RangeEntitiesInited)
			{
				return _RangeEntitiesCache;
			}
			_RangeEntitiesInited = true;
			int rangeEntitiesLength = Instance.RangeEntitiesLength;
			_RangeEntitiesCache = new List<int>(rangeEntitiesLength);
			for (int i = 0; i < rangeEntitiesLength; i++)
			{
				_RangeEntitiesCache.Add(Instance.RangeEntities(i));
			}
			return _RangeEntitiesCache;
		}
	}

	public virtual IEntityLookAtPerform? EntityLookAtPerform
	{
		get
		{
			if (_EntityLookAtPerformInited)
			{
				return _EntityLookAtPerformCache;
			}
			_EntityLookAtPerformInited = true;
			_EntityLookAtPerformCache = IEntityLookAtPerform.Create(Instance.EntityLookAtPerform);
			return _EntityLookAtPerformCache;
		}
	}

	public static ILookAtBubbleEntityConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ILookAtBubbleEntityConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILookAtBubbleEntityConfig
		{
			Instance = instance.Value
		};
	}
}
