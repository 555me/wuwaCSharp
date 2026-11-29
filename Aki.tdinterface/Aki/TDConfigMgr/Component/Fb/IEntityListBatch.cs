using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IEntityListBatch : IEntityBatchType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IEntityListBatch Instance;

	private List<int> _EntityIdsCache;

	private bool _EntityIdsInited;

	public override EEntityBatchType Type => (EEntityBatchType)Instance.Type;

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

	public static IEntityListBatch Create(Aki.UniverseEditor.Interface.Fbs.Component.IEntityListBatch? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEntityListBatch
		{
			Instance = instance.Value
		};
	}
}
