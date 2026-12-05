using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISetMonsterMoveTarget : IExecBattleActionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISetMonsterMoveTarget Instance;

	private List<int> _MonsterEntityIdsCache;

	private bool _MonsterEntityIdsInited;

	public override EExecBattleActionType Type => (EExecBattleActionType)Instance.Type;

	public virtual int TargetEntityId => Instance.TargetEntityId;

	public virtual EMoveEvent? MoveEvent
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (EMoveEvent)Instance.MoveEvent;
		}
	}

	public virtual List<int> MonsterEntityIds
	{
		get
		{
			if (_MonsterEntityIdsInited)
			{
				return _MonsterEntityIdsCache;
			}
			_MonsterEntityIdsInited = true;
			int monsterEntityIdsLength = Instance.MonsterEntityIdsLength;
			_MonsterEntityIdsCache = new List<int>(monsterEntityIdsLength);
			for (int i = 0; i < monsterEntityIdsLength; i++)
			{
				_MonsterEntityIdsCache.Add(Instance.MonsterEntityIds(i));
			}
			return _MonsterEntityIdsCache;
		}
	}

	public static ISetMonsterMoveTarget Create(Aki.UniverseEditor.Interface.Fbs.Action.ISetMonsterMoveTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISetMonsterMoveTarget
		{
			Instance = instance.Value
		};
	}
}
