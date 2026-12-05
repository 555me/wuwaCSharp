using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IOperationsAfterEntityGroupFailure
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IOperationsAfterEntityGroupFailure Instance;

	private List<ActionInfo>? _ActionsCache;

	private bool _ActionsInited;

	public virtual bool? IsResetState
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsResetState;
		}
	}

	public virtual List<ActionInfo>? Actions
	{
		get
		{
			if (_ActionsInited)
			{
				return _ActionsCache;
			}
			_ActionsInited = true;
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int actionsLength = Instance.ActionsLength;
			_ActionsCache = new List<ActionInfo>(actionsLength);
			for (int i = 0; i < actionsLength; i++)
			{
				_ActionsCache.Add(ActionInfo.Create(Instance.Actions(i)));
			}
			return _ActionsCache;
		}
	}

	public static IOperationsAfterEntityGroupFailure Create(Aki.UniverseEditor.Interface.Fbs.Component.IOperationsAfterEntityGroupFailure? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IOperationsAfterEntityGroupFailure
		{
			Instance = instance.Value
		};
	}
}
