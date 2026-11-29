using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class RunActions : ActionParams
{
	private IRunActions Instance;

	private List<ActionInfo> _ActionListCache;

	private bool _ActionListInited;

	public virtual List<ActionInfo> ActionList
	{
		get
		{
			if (_ActionListInited)
			{
				return _ActionListCache;
			}
			_ActionListInited = true;
			int actionListLength = Instance.ActionListLength;
			_ActionListCache = new List<ActionInfo>(actionListLength);
			for (int i = 0; i < actionListLength; i++)
			{
				_ActionListCache.Add(ActionInfo.Create(Instance.ActionList(i)));
			}
			return _ActionListCache;
		}
	}

	public static RunActions Create(IRunActions? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new RunActions
		{
			Instance = instance.Value
		};
	}
}
