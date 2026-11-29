using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IWuWaGoInteractStateAction
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IWuWaGoInteractStateAction Instance;

	private List<ActionInfo> _ActionListCache;

	private bool _ActionListInited;

	public virtual string EntityState => Instance.EntityState;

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

	public static IWuWaGoInteractStateAction Create(Aki.UniverseEditor.Interface.Fbs.Component.IWuWaGoInteractStateAction? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWuWaGoInteractStateAction
		{
			Instance = instance.Value
		};
	}
}
