using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ISaveConfig
{
	protected Aki.TDConfigMgr.Quest.Fb.ISaveConfig? FbInstance;

	protected ISaveConfig_SetValue? PocoInterface;

	private IPosRollbackConfig _PosRollbackCfgCache;

	private bool _PosRollbackCfgInited;

	private List<Aki.TDConfigMgr.Action.ActionInfo>? _EnterActionsCache;

	private bool _EnterActionsInited;

	private List<IInitConditionActions>? _InitConditionActionsCache;

	private bool _InitConditionActionsInited;

	public virtual bool? IsTemp
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsTemp;
			}
			return PocoInterface?.IsTemp;
		}
		set
		{
			GetOrCreatePoco().IsTemp = value;
		}
	}

	public virtual bool? EnableRollbackWhileSwitchOnlineMode
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EnableRollbackWhileSwitchOnlineMode;
			}
			return PocoInterface?.EnableRollbackWhileSwitchOnlineMode;
		}
		set
		{
			GetOrCreatePoco().EnableRollbackWhileSwitchOnlineMode = value;
		}
	}

	public virtual bool? DisableRollbackWhileReconnect
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DisableRollbackWhileReconnect;
			}
			return PocoInterface?.DisableRollbackWhileReconnect;
		}
		set
		{
			GetOrCreatePoco().DisableRollbackWhileReconnect = value;
		}
	}

	public virtual IPosRollbackConfig? PosRollbackCfg
	{
		get
		{
			if (_PosRollbackCfgInited)
			{
				return _PosRollbackCfgCache;
			}
			_PosRollbackCfgInited = true;
			if (FbInstance != null)
			{
				_PosRollbackCfgCache = IPosRollbackConfig.Create(FbInstance.PosRollbackCfg);
			}
			else
			{
				_PosRollbackCfgCache = PocoInterface?.PosRollbackCfg;
			}
			return _PosRollbackCfgCache;
		}
		set
		{
			GetOrCreatePoco().PosRollbackCfg = value;
			_PosRollbackCfgInited = false;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.ActionInfo>? EnterActions
	{
		get
		{
			if (_EnterActionsInited)
			{
				return _EnterActionsCache;
			}
			_EnterActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> enterActions = FbInstance.EnterActions;
				if (enterActions != null)
				{
					_EnterActionsCache = new List<Aki.TDConfigMgr.Action.ActionInfo>(enterActions.Count);
					for (int i = 0; i < enterActions.Count; i++)
					{
						_EnterActionsCache.Add(Aki.TDConfigMgr.Action.ActionInfo.Create(enterActions[i]));
					}
				}
			}
			else
			{
				_EnterActionsCache = PocoInterface?.EnterActions;
			}
			return _EnterActionsCache;
		}
		set
		{
			GetOrCreatePoco().EnterActions = value;
			_EnterActionsInited = false;
		}
	}

	public virtual List<IInitConditionActions>? InitConditionActions
	{
		get
		{
			if (_InitConditionActionsInited)
			{
				return _InitConditionActionsCache;
			}
			_InitConditionActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Quest.Fb.IInitConditionActions> initConditionActions = FbInstance.InitConditionActions;
				if (initConditionActions != null)
				{
					_InitConditionActionsCache = new List<IInitConditionActions>(initConditionActions.Count);
					for (int i = 0; i < initConditionActions.Count; i++)
					{
						_InitConditionActionsCache.Add(IInitConditionActions.Create(initConditionActions[i]));
					}
				}
			}
			else
			{
				_InitConditionActionsCache = PocoInterface?.InitConditionActions;
			}
			return _InitConditionActionsCache;
		}
		set
		{
			GetOrCreatePoco().InitConditionActions = value;
			_InitConditionActionsInited = false;
		}
	}

	private ISaveConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISaveConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISaveConfig_SetValue());
	}

	public static ISaveConfig Create(Aki.TDConfigMgr.Quest.Fb.ISaveConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISaveConfig
		{
			FbInstance = instance
		};
	}

	public static ISaveConfig CreateFromSetValue(ISaveConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISaveConfig
		{
			PocoInterface = value
		};
	}

	public ISaveConfig_SetValue ToSetValue()
	{
		return new ISaveConfig_SetValue
		{
			IsTemp = IsTemp,
			EnableRollbackWhileSwitchOnlineMode = EnableRollbackWhileSwitchOnlineMode,
			DisableRollbackWhileReconnect = DisableRollbackWhileReconnect,
			PosRollbackCfg = PosRollbackCfg,
			EnterActions = EnterActions,
			InitConditionActions = InitConditionActions
		};
	}
}
