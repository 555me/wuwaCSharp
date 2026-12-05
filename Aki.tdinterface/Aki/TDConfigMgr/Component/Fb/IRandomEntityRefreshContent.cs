using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IRandomEntityRefreshContent : IRefreshContent
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IRandomEntityRefreshContent Instance;

	private List<int> _EntityIdsCache;

	private bool _EntityIdsInited;

	public override ERefreshContent Type => (ERefreshContent)Instance.Type;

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

	public virtual bool? EdEnableSyncCamp => null;

	public static IRandomEntityRefreshContent Create(Aki.UniverseEditor.Interface.Fbs.Component.IRandomEntityRefreshContent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRandomEntityRefreshContent
		{
			Instance = instance.Value
		};
	}
}
