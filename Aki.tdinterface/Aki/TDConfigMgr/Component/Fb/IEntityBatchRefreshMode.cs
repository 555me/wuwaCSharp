using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IEntityBatchRefreshMode
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IEntityBatchRefreshMode Instance;

	private List<IEntityListBatch> _EntityBatchesCache;

	private bool _EntityBatchesInited;

	public virtual EEntityBatchRefreshMode Type => (EEntityBatchRefreshMode)Instance.Type;

	public virtual List<IEntityListBatch> EntityBatches
	{
		get
		{
			if (_EntityBatchesInited)
			{
				return _EntityBatchesCache;
			}
			_EntityBatchesInited = true;
			int entityBatchesLength = Instance.EntityBatchesLength;
			_EntityBatchesCache = new List<IEntityListBatch>(entityBatchesLength);
			for (int i = 0; i < entityBatchesLength; i++)
			{
				_EntityBatchesCache.Add(IEntityListBatch.Create(Instance.EntityBatches(i)));
			}
			return _EntityBatchesCache;
		}
	}

	public static IEntityBatchRefreshMode Create(Aki.UniverseEditor.Interface.Fbs.Component.IEntityBatchRefreshMode? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEntityBatchRefreshMode
		{
			Instance = instance.Value
		};
	}
}
