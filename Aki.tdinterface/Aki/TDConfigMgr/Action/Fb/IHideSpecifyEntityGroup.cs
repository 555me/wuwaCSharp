using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IHideSpecifyEntityGroup : IHideGroupType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IHideSpecifyEntityGroup Instance;

	private List<int> _EntityIdsCache;

	private bool _EntityIdsInited;

	public override EHideType Type => (EHideType)Instance.Type;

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

	public virtual bool? ForceClean
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.ForceClean;
		}
	}

	public static IHideSpecifyEntityGroup Create(Aki.UniverseEditor.Interface.Fbs.Action.IHideSpecifyEntityGroup? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHideSpecifyEntityGroup
		{
			Instance = instance.Value
		};
	}
}
