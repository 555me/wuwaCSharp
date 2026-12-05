using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISystemOption
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISystemOption Instance;

	private List<ActionInfo> _ActionsCache;

	private bool _ActionsInited;

	public virtual int? OptionId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.OptionId;
		}
	}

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

	public static ISystemOption Create(Aki.UniverseEditor.Interface.Fbs.Action.ISystemOption? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISystemOption
		{
			Instance = instance.Value
		};
	}
}
