using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class INotifyMonsterPlayStandbyTags : ISendBattleStateType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.INotifyMonsterPlayStandbyTags Instance;

	private List<IMonsterStandByConfig>? _StandbyConfigsCache;

	private bool _StandbyConfigsInited;

	public override ESetBattleStateType Type => (ESetBattleStateType)Instance.Type;

	public virtual List<IMonsterStandByConfig>? StandbyConfigs
	{
		get
		{
			if (_StandbyConfigsInited)
			{
				return _StandbyConfigsCache;
			}
			_StandbyConfigsInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int standbyConfigsLength = Instance.StandbyConfigsLength;
			_StandbyConfigsCache = new List<IMonsterStandByConfig>(standbyConfigsLength);
			for (int i = 0; i < standbyConfigsLength; i++)
			{
				_StandbyConfigsCache.Add(IMonsterStandByConfig.Create(Instance.StandbyConfigs(i)));
			}
			return _StandbyConfigsCache;
		}
	}

	public static INotifyMonsterPlayStandbyTags Create(Aki.UniverseEditor.Interface.Fbs.Action.INotifyMonsterPlayStandbyTags? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INotifyMonsterPlayStandbyTags
		{
			Instance = instance.Value
		};
	}
}
