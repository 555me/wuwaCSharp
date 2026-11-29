using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ISaveConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ISaveConfig Instance;

	private IPosRollbackConfig? _PosRollbackCfgCache;

	private bool _PosRollbackCfgInited;

	private List<ActionInfo>? _EnterActionsCache;

	private bool _EnterActionsInited;

	private List<IInitConditionActions>? _InitConditionActionsCache;

	private bool _InitConditionActionsInited;

	public virtual bool? IsTemp
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsTemp;
		}
	}

	public virtual bool? EnableRollbackWhileSwitchOnlineMode
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.EnableRollbackWhileSwitchOnlineMode;
		}
	}

	public virtual bool? DisableRollbackWhileReconnect
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.DisableRollbackWhileReconnect;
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
			_PosRollbackCfgCache = IPosRollbackConfig.Create(Instance.PosRollbackCfg);
			return _PosRollbackCfgCache;
		}
	}

	public virtual List<ActionInfo>? EnterActions
	{
		get
		{
			if (_EnterActionsInited)
			{
				return _EnterActionsCache;
			}
			_EnterActionsInited = true;
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			int enterActionsLength = Instance.EnterActionsLength;
			_EnterActionsCache = new List<ActionInfo>(enterActionsLength);
			for (int i = 0; i < enterActionsLength; i++)
			{
				_EnterActionsCache.Add(ActionInfo.Create(Instance.EnterActions(i)));
			}
			return _EnterActionsCache;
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
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			int initConditionActionsLength = Instance.InitConditionActionsLength;
			_InitConditionActionsCache = new List<IInitConditionActions>(initConditionActionsLength);
			for (int i = 0; i < initConditionActionsLength; i++)
			{
				_InitConditionActionsCache.Add(IInitConditionActions.Create(Instance.InitConditionActions(i)));
			}
			return _InitConditionActionsCache;
		}
	}

	public static ISaveConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.ISaveConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISaveConfig
		{
			Instance = instance.Value
		};
	}
}
