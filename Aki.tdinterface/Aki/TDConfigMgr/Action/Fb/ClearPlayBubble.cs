using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ClearPlayBubble : ActionParams
{
	private IClearPlayBubble Instance;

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

	public virtual bool? OnlyClearRedDot
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.OnlyClearRedDot;
		}
	}

	public static ClearPlayBubble Create(IClearPlayBubble? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ClearPlayBubble
		{
			Instance = instance.Value
		};
	}
}
