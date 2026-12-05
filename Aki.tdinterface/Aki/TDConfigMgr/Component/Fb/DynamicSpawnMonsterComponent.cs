using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class DynamicSpawnMonsterComponent : IComponentBase
{
	private IDynamicSpawnMonsterComponent Instance;

	private List<IConditionSpawnMonster> _GroupCache;

	private bool _GroupInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual List<IConditionSpawnMonster> Group
	{
		get
		{
			if (_GroupInited)
			{
				return _GroupCache;
			}
			_GroupInited = true;
			int groupLength = Instance.GroupLength;
			_GroupCache = new List<IConditionSpawnMonster>(groupLength);
			for (int i = 0; i < groupLength; i++)
			{
				_GroupCache.Add(IConditionSpawnMonster.Create(Instance.Group(i)));
			}
			return _GroupCache;
		}
	}

	public static DynamicSpawnMonsterComponent Create(IDynamicSpawnMonsterComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new DynamicSpawnMonsterComponent
		{
			Instance = instance.Value
		};
	}
}
