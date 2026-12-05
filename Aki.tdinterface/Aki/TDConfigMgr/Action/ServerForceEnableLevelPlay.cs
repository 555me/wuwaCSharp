using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ServerForceEnableLevelPlay : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ServerForceEnableLevelPlay? FbInstance;

	protected ServerForceEnableLevelPlay_SetValue? PocoInterface;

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

	private ServerForceEnableLevelPlay_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ServerForceEnableLevelPlay 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ServerForceEnableLevelPlay_SetValue());
	}

	public static ServerForceEnableLevelPlay Create(Aki.TDConfigMgr.Action.Fb.ServerForceEnableLevelPlay? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ServerForceEnableLevelPlay
		{
			FbInstance = instance
		};
	}

	public static ServerForceEnableLevelPlay CreateFromSetValue(ServerForceEnableLevelPlay_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ServerForceEnableLevelPlay
		{
			PocoInterface = value
		};
	}

	public ServerForceEnableLevelPlay_SetValue ToSetValue()
	{
		return new ServerForceEnableLevelPlay_SetValue
		{
			Configs = Configs
		};
	}
}
