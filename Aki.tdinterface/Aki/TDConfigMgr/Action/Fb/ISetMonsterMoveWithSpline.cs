using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISetMonsterMoveWithSpline : IExecBattleActionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISetMonsterMoveWithSpline Instance;

	private List<IMonsterMoveSplineConfig> _MoveSplineConfigsCache;

	private bool _MoveSplineConfigsInited;

	public override EExecBattleActionType Type => (EExecBattleActionType)Instance.Type;

	public virtual List<IMonsterMoveSplineConfig> MoveSplineConfigs
	{
		get
		{
			if (_MoveSplineConfigsInited)
			{
				return _MoveSplineConfigsCache;
			}
			_MoveSplineConfigsInited = true;
			int moveSplineConfigsLength = Instance.MoveSplineConfigsLength;
			_MoveSplineConfigsCache = new List<IMonsterMoveSplineConfig>(moveSplineConfigsLength);
			for (int i = 0; i < moveSplineConfigsLength; i++)
			{
				_MoveSplineConfigsCache.Add(IMonsterMoveSplineConfig.Create(Instance.MoveSplineConfigs(i)));
			}
			return _MoveSplineConfigsCache;
		}
	}

	public static ISetMonsterMoveWithSpline Create(Aki.UniverseEditor.Interface.Fbs.Action.ISetMonsterMoveWithSpline? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISetMonsterMoveWithSpline
		{
			Instance = instance.Value
		};
	}
}
