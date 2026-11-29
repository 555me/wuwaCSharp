using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISequenceBatchRefresh : IEntityBatchRefreshMode
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISequenceBatchRefresh Instance;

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

	public virtual bool? IsRestartAfterAllBatchesFinished
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsRestartAfterAllBatchesFinished;
		}
	}

	public static ISequenceBatchRefresh Create(Aki.UniverseEditor.Interface.Fbs.Component.ISequenceBatchRefresh? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISequenceBatchRefresh
		{
			Instance = instance.Value
		};
	}
}
