using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class INearestEntity : ITeleportConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.INearestEntity Instance;

	private List<int> _EntityIdsCache;

	private bool _EntityIdsInited;

	public override ETeleportType Type => (ETeleportType)Instance.Type;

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

	public static INearestEntity Create(Aki.UniverseEditor.Interface.Fbs.Action.INearestEntity? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INearestEntity
		{
			Instance = instance.Value
		};
	}
}
