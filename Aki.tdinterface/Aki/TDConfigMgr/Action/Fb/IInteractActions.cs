using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IInteractActions : IInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IInteractActions Instance;

	private List<ActionInfo> _ActionsCache;

	private bool _ActionsInited;

	public override EInteractOption Type => (EInteractOption)Instance.Type;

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

	public static IInteractActions Create(Aki.UniverseEditor.Interface.Fbs.Action.IInteractActions? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInteractActions
		{
			Instance = instance.Value
		};
	}
}
