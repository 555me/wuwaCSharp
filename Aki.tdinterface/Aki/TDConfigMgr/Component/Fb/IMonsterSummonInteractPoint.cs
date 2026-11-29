using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMonsterSummonInteractPoint : IExploreSkillInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMonsterSummonInteractPoint Instance;

	private List<ActionInfo>? _ActionsCache;

	private bool _ActionsInited;

	public override EExploreSkillInteractType Type => (EExploreSkillInteractType)Instance.Type;

	public virtual float Range => Instance.Range;

	public virtual List<ActionInfo>? Actions
	{
		get
		{
			if (_ActionsInited)
			{
				return _ActionsCache;
			}
			_ActionsInited = true;
			if ((Instance.NullMask & 1) == 0)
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

	public static IMonsterSummonInteractPoint Create(Aki.UniverseEditor.Interface.Fbs.Component.IMonsterSummonInteractPoint? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMonsterSummonInteractPoint
		{
			Instance = instance.Value
		};
	}
}
