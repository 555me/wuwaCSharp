using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IQteCallback
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IQteCallback Instance;

	private List<ActionInfo> _ActionsCache;

	private bool _ActionsInited;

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

	public virtual string? SendSelfEvent => Instance.SendSelfEvent;

	public static IQteCallback Create(Aki.UniverseEditor.Interface.Fbs.Component.IQteCallback? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IQteCallback
		{
			Instance = instance.Value
		};
	}
}
