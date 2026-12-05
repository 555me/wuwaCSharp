using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IRandomBatchRefresh : IEntityBatchRefreshMode
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IRandomBatchRefresh Instance;

	private List<IEntityListBatch> _EntityBatchesCache;

	private bool _EntityBatchesInited;

	public override EEntityBatchRefreshMode Type => (EEntityBatchRefreshMode)Instance.Type;

	public override List<IEntityListBatch> EntityBatches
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

	public static IRandomBatchRefresh Create(Aki.UniverseEditor.Interface.Fbs.Component.IRandomBatchRefresh? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRandomBatchRefresh
		{
			Instance = instance.Value
		};
	}
}
