using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISendBattleEventsForMonsterSummon : IExecBattleActionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISendBattleEventsForMonsterSummon Instance;

	private List<ISendBattleEventsForMonsterSummonConfig> _ConfigsCache;

	private bool _ConfigsInited;

	public override EExecBattleActionType Type => (EExecBattleActionType)Instance.Type;

	public virtual List<ISendBattleEventsForMonsterSummonConfig> Configs
	{
		get
		{
			if (_ConfigsInited)
			{
				return _ConfigsCache;
			}
			_ConfigsInited = true;
			int configsLength = Instance.ConfigsLength;
			_ConfigsCache = new List<ISendBattleEventsForMonsterSummonConfig>(configsLength);
			for (int i = 0; i < configsLength; i++)
			{
				_ConfigsCache.Add(ISendBattleEventsForMonsterSummonConfig.Create(Instance.Configs(i)));
			}
			return _ConfigsCache;
		}
	}

	public static ISendBattleEventsForMonsterSummon Create(Aki.UniverseEditor.Interface.Fbs.Action.ISendBattleEventsForMonsterSummon? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISendBattleEventsForMonsterSummon
		{
			Instance = instance.Value
		};
	}
}
