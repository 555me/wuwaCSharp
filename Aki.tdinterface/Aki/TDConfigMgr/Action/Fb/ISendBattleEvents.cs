using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISendBattleEvents : IExecBattleActionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISendBattleEvents Instance;

	private List<ISetBattleTagConfig> _ConfigsCache;

	private bool _ConfigsInited;

	public override EExecBattleActionType Type => (EExecBattleActionType)Instance.Type;

	public virtual List<ISetBattleTagConfig> Configs
	{
		get
		{
			if (_ConfigsInited)
			{
				return _ConfigsCache;
			}
			_ConfigsInited = true;
			int configsLength = Instance.ConfigsLength;
			_ConfigsCache = new List<ISetBattleTagConfig>(configsLength);
			for (int i = 0; i < configsLength; i++)
			{
				_ConfigsCache.Add(ISetBattleTagConfig.Create(Instance.Configs(i)));
			}
			return _ConfigsCache;
		}
	}

	public static ISendBattleEvents Create(Aki.UniverseEditor.Interface.Fbs.Action.ISendBattleEvents? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISendBattleEvents
		{
			Instance = instance.Value
		};
	}
}
