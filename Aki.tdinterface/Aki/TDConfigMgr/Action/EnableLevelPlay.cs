using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class EnableLevelPlay : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.EnableLevelPlay? FbInstance;

	protected EnableLevelPlay_SetValue? PocoInterface;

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
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.IEnableLevelPlayConfig> configs = FbInstance.Configs;
				if (configs != null)
				{
					_ConfigsCache = new List<IEnableLevelPlayConfig>(configs.Count);
					for (int i = 0; i < configs.Count; i++)
					{
						_ConfigsCache.Add(IEnableLevelPlayConfig.Create(configs[i]));
					}
				}
			}
			else
			{
				_ConfigsCache = PocoInterface?.Configs;
			}
			return _ConfigsCache;
		}
		set
		{
			GetOrCreatePoco().Configs = value;
			_ConfigsInited = false;
		}
	}

	public virtual EPlayerType? TargetPlayer
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetPlayer;
			}
			return PocoInterface?.TargetPlayer;
		}
		set
		{
			GetOrCreatePoco().TargetPlayer = value;
		}
	}

	private EnableLevelPlay_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("EnableLevelPlay 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new EnableLevelPlay_SetValue());
	}

	public static EnableLevelPlay Create(Aki.TDConfigMgr.Action.Fb.EnableLevelPlay? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new EnableLevelPlay
		{
			FbInstance = instance
		};
	}

	public static EnableLevelPlay CreateFromSetValue(EnableLevelPlay_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new EnableLevelPlay
		{
			PocoInterface = value
		};
	}

	public EnableLevelPlay_SetValue ToSetValue()
	{
		return new EnableLevelPlay_SetValue
		{
			Configs = Configs,
			TargetPlayer = TargetPlayer
		};
	}
}
