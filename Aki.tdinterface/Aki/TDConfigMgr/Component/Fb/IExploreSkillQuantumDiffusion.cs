using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IExploreSkillQuantumDiffusion : IExploreSkillInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IExploreSkillQuantumDiffusion Instance;

	private List<ActionInfo>? _ActionsCache;

	private bool _ActionsInited;

	public override EExploreSkillInteractType Type => (EExploreSkillInteractType)Instance.Type;

	public virtual bool? NeedFollowShooter
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.NeedFollowShooter;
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

	public static IExploreSkillQuantumDiffusion Create(Aki.UniverseEditor.Interface.Fbs.Component.IExploreSkillQuantumDiffusion? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IExploreSkillQuantumDiffusion
		{
			Instance = instance.Value
		};
	}
}
