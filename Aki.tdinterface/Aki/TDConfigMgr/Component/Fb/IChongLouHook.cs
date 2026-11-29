using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IChongLouHook : IHookInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IChongLouHook Instance;

	private List<ActionInfo>? _HookActionsCache;

	private bool _HookActionsInited;

	private List<ActionInfo>? _ExitHookActionsCache;

	private bool _ExitHookActionsInited;

	private List<ActionInfo>? _FinishActionsCache;

	private bool _FinishActionsInited;

	private IClientHookActionConfig? _ClientHookActionConfigCache;

	private bool _ClientHookActionConfigInited;

	public override EHookInteractType Type => (EHookInteractType)Instance.Type;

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

	public virtual float HookMoveSpeed => Instance.HookMoveSpeed;

	public virtual float Acceleration => Instance.Acceleration;

	public virtual float? LateralMoveSpeed
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.LateralMoveSpeed;
		}
	}

	public virtual float? LateralAccelerateTime
	{
		get
		{
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			return Instance.LateralAccelerateTime;
		}
	}

	public virtual float? LateralDecelerateTime
	{
		get
		{
			if ((Instance.NullMask & 0x20) == 0)
			{
				return null;
			}
			return Instance.LateralDecelerateTime;
		}
	}

	public virtual float? MaxLateralOffset
	{
		get
		{
			if ((Instance.NullMask & 0x40) == 0)
			{
				return null;
			}
			return Instance.MaxLateralOffset;
		}
	}

	public virtual float? VerticalMoveSpeed
	{
		get
		{
			if ((Instance.NullMask & 0x80) == 0)
			{
				return null;
			}
			return Instance.VerticalMoveSpeed;
		}
	}

	public virtual float? VerticalAccelerateTime
	{
		get
		{
			if ((Instance.NullMask & 0x100) == 0)
			{
				return null;
			}
			return Instance.VerticalAccelerateTime;
		}
	}

	public virtual float? VerticalDecelerateTime
	{
		get
		{
			if ((Instance.NullMask & 0x200) == 0)
			{
				return null;
			}
			return Instance.VerticalDecelerateTime;
		}
	}

	public static IChongLouHook Create(Aki.UniverseEditor.Interface.Fbs.Component.IChongLouHook? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IChongLouHook
		{
			Instance = instance.Value
		};
	}
}
