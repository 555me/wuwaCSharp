using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IQuickHackSkillContent
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IQuickHackSkillContent Instance;

	private List<ActionInfo> _ActionsCache;

	private bool _ActionsInited;

	public virtual string EntityState => Instance.EntityState;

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

	public static IQuickHackSkillContent Create(Aki.UniverseEditor.Interface.Fbs.Component.IQuickHackSkillContent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IQuickHackSkillContent
		{
			Instance = instance.Value
		};
	}
}
