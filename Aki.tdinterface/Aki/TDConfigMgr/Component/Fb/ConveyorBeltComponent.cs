using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ConveyorBeltComponent : IComponentBase
{
	private IConveyorBeltComponent Instance;

	private List<IConveyorBeltState> _StateGroupsCache;

	private bool _StateGroupsInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual List<IConveyorBeltState> StateGroups
	{
		get
		{
			if (_StateGroupsInited)
			{
				return _StateGroupsCache;
			}
			_StateGroupsInited = true;
			int stateGroupsLength = Instance.StateGroupsLength;
			_StateGroupsCache = new List<IConveyorBeltState>(stateGroupsLength);
			for (int i = 0; i < stateGroupsLength; i++)
			{
				_StateGroupsCache.Add(IConveyorBeltState.Create(Instance.StateGroups(i)));
			}
			return _StateGroupsCache;
		}
	}

	public static ConveyorBeltComponent Create(IConveyorBeltComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ConveyorBeltComponent
		{
			Instance = instance.Value
		};
	}
}
