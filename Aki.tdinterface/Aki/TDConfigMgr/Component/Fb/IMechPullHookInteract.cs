using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMechPullHookInteract : IMechHookInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMechPullHookInteract Instance;

	private List<ActionInfo>? _HookActionsCache;

	private bool _HookActionsInited;

	private List<ActionInfo>? _ExitHookActionsCache;

	private bool _ExitHookActionsInited;

	private List<ActionInfo>? _FinishActionsCache;

	private bool _FinishActionsInited;

	private IClientHookActionConfig? _ClientHookActionConfigCache;

	private bool _ClientHookActionConfigInited;

	public override EMechHookInteractType Type => (EMechHookInteractType)Instance.Type;

	public override List<ActionInfo>? HookActions
	{
		get
		{
			if (_HookActionsInited)
			{
				return _HookActionsCache;
			}
			_HookActionsInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int hookActionsLength = Instance.HookActionsLength;
			_HookActionsCache = new List<ActionInfo>(hookActionsLength);
			for (int i = 0; i < hookActionsLength; i++)
			{
				_HookActionsCache.Add(ActionInfo.Create(Instance.HookActions(i)));
			}
			return _HookActionsCache;
		}
	}

	public override List<ActionInfo>? ExitHookActions
	{
		get
		{
			if (_ExitHookActionsInited)
			{
				return _ExitHookActionsCache;
			}
			_ExitHookActionsInited = true;
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int exitHookActionsLength = Instance.ExitHookActionsLength;
			_ExitHookActionsCache = new List<ActionInfo>(exitHookActionsLength);
			for (int i = 0; i < exitHookActionsLength; i++)
			{
				_ExitHookActionsCache.Add(ActionInfo.Create(Instance.ExitHookActions(i)));
			}
			return _ExitHookActionsCache;
		}
	}

	public override List<ActionInfo>? FinishActions
	{
		get
		{
			if (_FinishActionsInited)
			{
				return _FinishActionsCache;
			}
			_FinishActionsInited = true;
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			int finishActionsLength = Instance.FinishActionsLength;
			_FinishActionsCache = new List<ActionInfo>(finishActionsLength);
			for (int i = 0; i < finishActionsLength; i++)
			{
				_FinishActionsCache.Add(ActionInfo.Create(Instance.FinishActions(i)));
			}
			return _FinishActionsCache;
		}
	}

	public override IClientHookActionConfig? ClientHookActionConfig
	{
		get
		{
			if (_ClientHookActionConfigInited)
			{
				return _ClientHookActionConfigCache;
			}
			_ClientHookActionConfigInited = true;
			_ClientHookActionConfigCache = IClientHookActionConfig.Create(Instance.ClientHookActionConfig);
			return _ClientHookActionConfigCache;
		}
	}

	public virtual bool? IsPlayPullProgress
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.IsPlayPullProgress;
		}
	}

	public virtual float? PullMoveSpeed
	{
		get
		{
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			return Instance.PullMoveSpeed;
		}
	}

	public virtual bool? IsFixedWhenNotMech
	{
		get
		{
			if ((Instance.NullMask & 0x20) == 0)
			{
				return null;
			}
			return Instance.IsFixedWhenNotMech;
		}
	}

	public virtual bool? DisableAreaEffect
	{
		get
		{
			if ((Instance.NullMask & 0x40) == 0)
			{
				return null;
			}
			return Instance.DisableAreaEffect;
		}
	}

	public virtual bool? DisableCollectEffect
	{
		get
		{
			if ((Instance.NullMask & 0x80) == 0)
			{
				return null;
			}
			return Instance.DisableCollectEffect;
		}
	}

	public static IMechPullHookInteract Create(Aki.UniverseEditor.Interface.Fbs.Component.IMechPullHookInteract? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMechPullHookInteract
		{
			Instance = instance.Value
		};
	}
}
