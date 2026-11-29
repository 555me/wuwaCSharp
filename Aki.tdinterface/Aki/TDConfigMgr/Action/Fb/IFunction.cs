using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFunction
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFunction Instance;

	private List<ActionInfo> _ActionsCache;

	private bool _ActionsInited;

	public virtual string Name => Instance.Name;

	public virtual List<ActionInfo> Actions
	{
		get
		{
			if (_ActionsInited)
			{
				return _ActionsCache;
			}
			_ActionsInited = true;
			int actionsLength = Instance.ActionsLength;
			_ActionsCache = new List<ActionInfo>(actionsLength);
			for (int i = 0; i < actionsLength; i++)
			{
				_ActionsCache.Add(ActionInfo.Create(Instance.Actions(i)));
			}
			return _ActionsCache;
		}
	}

	public static IFunction Create(Aki.UniverseEditor.Interface.Fbs.Action.IFunction? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFunction
		{
			Instance = instance.Value
		};
	}
}
