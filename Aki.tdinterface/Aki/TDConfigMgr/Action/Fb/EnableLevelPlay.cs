using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class EnableLevelPlay : ActionParams
{
	private IEnableLevelPlay Instance;

	private List<IEnableLevelPlayConfig> _ConfigsCache;

	private bool _ConfigsInited;

	public virtual List<IEnableLevelPlayConfig> Configs
	{
		get
		{
			if (_ConfigsInited)
			{
				return _ConfigsCache;
			}
			_ConfigsInited = true;
			int configsLength = Instance.ConfigsLength;
			_ConfigsCache = new List<IEnableLevelPlayConfig>(configsLength);
			for (int i = 0; i < configsLength; i++)
			{
				_ConfigsCache.Add(IEnableLevelPlayConfig.Create(Instance.Configs(i)));
			}
			return _ConfigsCache;
		}
	}

	public virtual EPlayerType? TargetPlayer
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (EPlayerType)Instance.TargetPlayer;
		}
	}

	public static EnableLevelPlay Create(IEnableLevelPlay? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new EnableLevelPlay
		{
			Instance = instance.Value
		};
	}
}
