using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SetEntityClientVisibleSave : ActionParams
{
	private ISetEntityClientVisibleSave Instance;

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

	public virtual bool Visible => Instance.Visible;

	public static SetEntityClientVisibleSave Create(ISetEntityClientVisibleSave? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SetEntityClientVisibleSave
		{
			Instance = instance.Value
		};
	}
}
