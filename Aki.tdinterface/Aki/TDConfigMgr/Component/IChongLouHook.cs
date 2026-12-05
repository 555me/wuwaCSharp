using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IChongLouHook : IHookInteractType
{
	protected new Aki.TDConfigMgr.Component.Fb.IChongLouHook? FbInstance;

	protected new IChongLouHook_SetValue? PocoInterface;

	private List<Aki.TDConfigMgr.Action.ActionInfo>? _HookActionsCache;

	private bool _HookActionsInited;

	private List<Aki.TDConfigMgr.Action.ActionInfo>? _ExitHookActionsCache;

	private bool _ExitHookActionsInited;

	private List<Aki.TDConfigMgr.Action.ActionInfo>? _FinishActionsCache;

	private bool _FinishActionsInited;

	private IClientHookActionConfig _ClientHookActionConfigCache;

	private bool _ClientHookActionConfigInited;

	public override EHookInteractType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EHookInteractType.FixedPointHook;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override List<Aki.TDConfigMgr.Action.ActionInfo>? HookActions
	{
		get
		{
			if (_HookActionsInited)
			{
				return _HookActionsCache;
			}
			_HookActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> hookActions = FbInstance.HookActions;
				if (hookActions != null)
				{
					_HookActionsCache = new List<Aki.TDConfigMgr.Action.ActionInfo>(hookActions.Count);
					for (int i = 0; i < hookActions.Count; i++)
					{
						_HookActionsCache.Add(Aki.TDConfigMgr.Action.ActionInfo.Create(hookActions[i]));
					}
				}
			}
			else
			{
				_HookActionsCache = PocoInterface?.HookActions;
			}
			return _HookActionsCache;
		}
		set
		{
			GetOrCreatePoco().HookActions = value;
			_HookActionsInited = false;
		}
	}

	public override List<Aki.TDConfigMgr.Action.ActionInfo>? ExitHookActions
	{
		get
		{
			if (_ExitHookActionsInited)
			{
				return _ExitHookActionsCache;
			}
			_ExitHookActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> exitHookActions = FbInstance.ExitHookActions;
				if (exitHookActions != null)
				{
					_ExitHookActionsCache = new List<Aki.TDConfigMgr.Action.ActionInfo>(exitHookActions.Count);
					for (int i = 0; i < exitHookActions.Count; i++)
					{
						_ExitHookActionsCache.Add(Aki.TDConfigMgr.Action.ActionInfo.Create(exitHookActions[i]));
					}
				}
			}
			else
			{
				_ExitHookActionsCache = PocoInterface?.ExitHookActions;
			}
			return _ExitHookActionsCache;
		}
		set
		{
			GetOrCreatePoco().ExitHookActions = value;
			_ExitHookActionsInited = false;
		}
	}

	public override List<Aki.TDConfigMgr.Action.ActionInfo>? FinishActions
	{
		get
		{
			if (_FinishActionsInited)
			{
				return _FinishActionsCache;
			}
			_FinishActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> finishActions = FbInstance.FinishActions;
				if (finishActions != null)
				{
					_FinishActionsCache = new List<Aki.TDConfigMgr.Action.ActionInfo>(finishActions.Count);
					for (int i = 0; i < finishActions.Count; i++)
					{
						_FinishActionsCache.Add(Aki.TDConfigMgr.Action.ActionInfo.Create(finishActions[i]));
					}
				}
			}
			else
			{
				_FinishActionsCache = PocoInterface?.FinishActions;
			}
			return _FinishActionsCache;
		}
		set
		{
			GetOrCreatePoco().FinishActions = value;
			_FinishActionsInited = false;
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
			if (FbInstance != null)
			{
				_ClientHookActionConfigCache = IClientHookActionConfig.Create(FbInstance.ClientHookActionConfig);
			}
			else
			{
				_ClientHookActionConfigCache = PocoInterface?.ClientHookActionConfig;
			}
			return _ClientHookActionConfigCache;
		}
		set
		{
			GetOrCreatePoco().ClientHookActionConfig = value;
			_ClientHookActionConfigInited = false;
		}
	}

	public virtual float HookMoveSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HookMoveSpeed;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.HookMoveSpeed;
		}
		set
		{
			GetOrCreatePoco().HookMoveSpeed = value;
		}
	}

	public virtual float Acceleration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Acceleration;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Acceleration;
		}
		set
		{
			GetOrCreatePoco().Acceleration = value;
		}
	}

	public virtual float? LateralMoveSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LateralMoveSpeed;
			}
			return PocoInterface?.LateralMoveSpeed;
		}
		set
		{
			GetOrCreatePoco().LateralMoveSpeed = value;
		}
	}

	public virtual float? LateralAccelerateTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LateralAccelerateTime;
			}
			return PocoInterface?.LateralAccelerateTime;
		}
		set
		{
			GetOrCreatePoco().LateralAccelerateTime = value;
		}
	}

	public virtual float? LateralDecelerateTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LateralDecelerateTime;
			}
			return PocoInterface?.LateralDecelerateTime;
		}
		set
		{
			GetOrCreatePoco().LateralDecelerateTime = value;
		}
	}

	public virtual float? MaxLateralOffset
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxLateralOffset;
			}
			return PocoInterface?.MaxLateralOffset;
		}
		set
		{
			GetOrCreatePoco().MaxLateralOffset = value;
		}
	}

	public virtual float? VerticalMoveSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.VerticalMoveSpeed;
			}
			return PocoInterface?.VerticalMoveSpeed;
		}
		set
		{
			GetOrCreatePoco().VerticalMoveSpeed = value;
		}
	}

	public virtual float? VerticalAccelerateTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.VerticalAccelerateTime;
			}
			return PocoInterface?.VerticalAccelerateTime;
		}
		set
		{
			GetOrCreatePoco().VerticalAccelerateTime = value;
		}
	}

	public virtual float? VerticalDecelerateTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.VerticalDecelerateTime;
			}
			return PocoInterface?.VerticalDecelerateTime;
		}
		set
		{
			GetOrCreatePoco().VerticalDecelerateTime = value;
		}
	}

	private IChongLouHook_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IChongLouHook 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IChongLouHook_SetValue());
	}

	public static IChongLouHook Create(Aki.TDConfigMgr.Component.Fb.IChongLouHook? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IChongLouHook
		{
			FbInstance = instance
		};
	}

	public static IChongLouHook CreateFromSetValue(IChongLouHook_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IChongLouHook
		{
			PocoInterface = value
		};
	}

	public new IChongLouHook_SetValue ToSetValue()
	{
		return new IChongLouHook_SetValue
		{
			Type = Type,
			HookActions = HookActions,
			ExitHookActions = ExitHookActions,
			FinishActions = FinishActions,
			ClientHookActionConfig = ClientHookActionConfig,
			HookMoveSpeed = HookMoveSpeed,
			Acceleration = Acceleration,
			LateralMoveSpeed = LateralMoveSpeed,
			LateralAccelerateTime = LateralAccelerateTime,
			LateralDecelerateTime = LateralDecelerateTime,
			MaxLateralOffset = MaxLateralOffset,
			VerticalMoveSpeed = VerticalMoveSpeed,
			VerticalAccelerateTime = VerticalAccelerateTime,
			VerticalDecelerateTime = VerticalDecelerateTime
		};
	}
}
