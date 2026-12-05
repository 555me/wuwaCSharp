using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPatrol : IComponentBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPatrol Instance;

	private List<int>? _SplineEntityIdsCache;

	private bool _SplineEntityIdsInited;

	private List<IPatrolAction>? _ActionsCache;

	private bool _ActionsInited;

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

	public virtual int SplineEntityId => Instance.SplineEntityId;

	public virtual List<int>? SplineEntityIds
	{
		get
		{
			if (_SplineEntityIdsInited)
			{
				return _SplineEntityIdsCache;
			}
			_SplineEntityIdsInited = true;
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int splineEntityIdsLength = Instance.SplineEntityIdsLength;
			_SplineEntityIdsCache = new List<int>(splineEntityIdsLength);
			for (int i = 0; i < splineEntityIdsLength; i++)
			{
				_SplineEntityIdsCache.Add(Instance.SplineEntityIds(i));
			}
			return _SplineEntityIdsCache;
		}
	}

	public virtual bool IsCircle => Instance.IsCircle;

	public virtual List<IPatrolAction>? Actions
	{
		get
		{
			if (_ActionsInited)
			{
				return _ActionsCache;
			}
			_ActionsInited = true;
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			int actionsLength = Instance.ActionsLength;
			_ActionsCache = new List<IPatrolAction>(actionsLength);
			for (int i = 0; i < actionsLength; i++)
			{
				_ActionsCache.Add(IPatrolAction.Create(Instance.Actions(i)));
			}
			return _ActionsCache;
		}
	}

	public static IPatrol Create(Aki.UniverseEditor.Interface.Fbs.Component.IPatrol? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPatrol
		{
			Instance = instance.Value
		};
	}
}
