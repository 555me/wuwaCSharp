using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IClientSetMonsterMoveWithSpline : IExecClientBattleActionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IClientSetMonsterMoveWithSpline Instance;

	private List<IMonsterMoveSplineConfig> _MoveSplineConfigsCache;

	private bool _MoveSplineConfigsInited;

	public override EExecClientBattleActionType Type => (EExecClientBattleActionType)Instance.Type;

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

	public static IClientSetMonsterMoveWithSpline Create(Aki.UniverseEditor.Interface.Fbs.Action.IClientSetMonsterMoveWithSpline? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IClientSetMonsterMoveWithSpline
		{
			Instance = instance.Value
		};
	}
}
