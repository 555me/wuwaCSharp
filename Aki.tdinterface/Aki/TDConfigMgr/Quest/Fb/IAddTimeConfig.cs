using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IAddTimeConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IAddTimeConfig Instance;

	private IKillMonster? _MonsterConfigCache;

	private bool _MonsterConfigInited;

	private List<IAddTimeStateCondition>? _StateConfigCache;

	private bool _StateConfigInited;

	public virtual IKillMonster? MonsterConfig
	{
		get
		{
			if (_MonsterConfigInited)
			{
				return _MonsterConfigCache;
			}
			_MonsterConfigInited = true;
			_MonsterConfigCache = IKillMonster.Create(Instance.MonsterConfig);
			return _MonsterConfigCache;
		}
	}

	public virtual List<IAddTimeStateCondition>? StateConfig
	{
		get
		{
			if (_StateConfigInited)
			{
				return _StateConfigCache;
			}
			_StateConfigInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int stateConfigLength = Instance.StateConfigLength;
			_StateConfigCache = new List<IAddTimeStateCondition>(stateConfigLength);
			for (int i = 0; i < stateConfigLength; i++)
			{
				_StateConfigCache.Add(IAddTimeStateCondition.Create(Instance.StateConfig(i)));
			}
			return _StateConfigCache;
		}
	}

	public static IAddTimeConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.IAddTimeConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAddTimeConfig
		{
			Instance = instance.Value
		};
	}
}
