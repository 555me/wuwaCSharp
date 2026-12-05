using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IExitMonsterMoveTarget : IExecBattleActionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IExitMonsterMoveTarget Instance;

	private List<int> _TargetEntitiesCache;

	private bool _TargetEntitiesInited;

	public override EExecBattleActionType Type => (EExecBattleActionType)Instance.Type;

	public virtual List<int> TargetEntities
	{
		get
		{
			if (_TargetEntitiesInited)
			{
				return _TargetEntitiesCache;
			}
			_TargetEntitiesInited = true;
			int targetEntitiesLength = Instance.TargetEntitiesLength;
			_TargetEntitiesCache = new List<int>(targetEntitiesLength);
			for (int i = 0; i < targetEntitiesLength; i++)
			{
				_TargetEntitiesCache.Add(Instance.TargetEntities(i));
			}
			return _TargetEntitiesCache;
		}
	}

	public static IExitMonsterMoveTarget Create(Aki.UniverseEditor.Interface.Fbs.Action.IExitMonsterMoveTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IExitMonsterMoveTarget
		{
			Instance = instance.Value
		};
	}
}
