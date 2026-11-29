using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IDurabilityStateConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IDurabilityStateConfig Instance;

	private List<IDurabilityState> _DurabilityStatesCache;

	private bool _DurabilityStatesInited;

	public virtual bool? NonDestructable
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.NonDestructable;
		}
	}

	public virtual List<IDurabilityState> DurabilityStates
	{
		get
		{
			if (_DurabilityStatesInited)
			{
				return _DurabilityStatesCache;
			}
			_DurabilityStatesInited = true;
			int durabilityStatesLength = Instance.DurabilityStatesLength;
			_DurabilityStatesCache = new List<IDurabilityState>(durabilityStatesLength);
			for (int i = 0; i < durabilityStatesLength; i++)
			{
				_DurabilityStatesCache.Add(IDurabilityState.Create(Instance.DurabilityStates(i)));
			}
			return _DurabilityStatesCache;
		}
	}

	public static IDurabilityStateConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IDurabilityStateConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDurabilityStateConfig
		{
			Instance = instance.Value
		};
	}
}
