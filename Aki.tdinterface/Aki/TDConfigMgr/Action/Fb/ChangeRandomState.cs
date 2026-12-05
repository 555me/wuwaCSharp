using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ChangeRandomState : ActionParams
{
	private IChangeRandomState Instance;

	private List<int> _StateIdsCache;

	private bool _StateIdsInited;

	public virtual List<int> StateIds
	{
		get
		{
			if (_StateIdsInited)
			{
				return _StateIdsCache;
			}
			_StateIdsInited = true;
			int stateIdsLength = Instance.StateIdsLength;
			_StateIdsCache = new List<int>(stateIdsLength);
			for (int i = 0; i < stateIdsLength; i++)
			{
				_StateIdsCache.Add(Instance.StateIds(i));
			}
			return _StateIdsCache;
		}
	}

	public static ChangeRandomState Create(IChangeRandomState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ChangeRandomState
		{
			Instance = instance.Value
		};
	}
}
