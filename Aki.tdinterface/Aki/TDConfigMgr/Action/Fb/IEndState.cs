using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IEndState
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IEndState Instance;

	private List<int>? _StayFlowMontageActorsCache;

	private bool _StayFlowMontageActorsInited;

	public virtual List<int>? StayFlowMontageActors
	{
		get
		{
			if (_StayFlowMontageActorsInited)
			{
				return _StayFlowMontageActorsCache;
			}
			_StayFlowMontageActorsInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int stayFlowMontageActorsLength = Instance.StayFlowMontageActorsLength;
			_StayFlowMontageActorsCache = new List<int>(stayFlowMontageActorsLength);
			for (int i = 0; i < stayFlowMontageActorsLength; i++)
			{
				_StayFlowMontageActorsCache.Add(Instance.StayFlowMontageActors(i));
			}
			return _StayFlowMontageActorsCache;
		}
	}

	public static IEndState Create(Aki.UniverseEditor.Interface.Fbs.Action.IEndState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEndState
		{
			Instance = instance.Value
		};
	}
}
