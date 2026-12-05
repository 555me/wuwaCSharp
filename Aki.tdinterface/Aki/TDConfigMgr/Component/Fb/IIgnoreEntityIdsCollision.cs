using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IIgnoreEntityIdsCollision
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IIgnoreEntityIdsCollision Instance;

	private List<int> _EntityIdsCache;

	private bool _EntityIdsInited;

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

	public static IIgnoreEntityIdsCollision Create(Aki.UniverseEditor.Interface.Fbs.Component.IIgnoreEntityIdsCollision? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IIgnoreEntityIdsCollision
		{
			Instance = instance.Value
		};
	}
}
