using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMotorPullInteract : IHookInteractType
{
	protected new Aki.TDConfigMgr.Component.Fb.IMotorPullInteract? FbInstance;

	protected new IMotorPullInteract_SetValue? PocoInterface;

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

	public virtual bool? IsPlayPullProgress
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsPlayPullProgress;
			}
			return PocoInterface?.IsPlayPullProgress;
		}
		set
		{
			GetOrCreatePoco().IsPlayPullProgress = value;
		}
	}

	public virtual float? PullMoveSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PullMoveSpeed;
			}
			return PocoInterface?.PullMoveSpeed;
		}
		set
		{
			GetOrCreatePoco().PullMoveSpeed = value;
		}
	}

	public virtual bool? IsFixedWhenNotRide
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsFixedWhenNotRide;
			}
			return PocoInterface?.IsFixedWhenNotRide;
		}
		set
		{
			GetOrCreatePoco().IsFixedWhenNotRide = value;
		}
	}

	public virtual bool? DisableAreaEffect
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DisableAreaEffect;
			}
			return PocoInterface?.DisableAreaEffect;
		}
		set
		{
			GetOrCreatePoco().DisableAreaEffect = value;
		}
	}

	public virtual bool? DisableCollectEffect
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DisableCollectEffect;
			}
			return PocoInterface?.DisableCollectEffect;
		}
		set
		{
			GetOrCreatePoco().DisableCollectEffect = value;
		}
	}

	private IMotorPullInteract_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMotorPullInteract 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMotorPullInteract_SetValue());
	}

	public static IMotorPullInteract Create(Aki.TDConfigMgr.Component.Fb.IMotorPullInteract? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMotorPullInteract
		{
			FbInstance = instance
		};
	}

	public static IMotorPullInteract CreateFromSetValue(IMotorPullInteract_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMotorPullInteract
		{
			PocoInterface = value
		};
	}

	public new IMotorPullInteract_SetValue ToSetValue()
	{
		return new IMotorPullInteract_SetValue
		{
			Type = Type,
			HookActions = HookActions,
			ExitHookActions = ExitHookActions,
			FinishActions = FinishActions,
			ClientHookActionConfig = ClientHookActionConfig,
			IsPlayPullProgress = IsPlayPullProgress,
			PullMoveSpeed = PullMoveSpeed,
			IsFixedWhenNotRide = IsFixedWhenNotRide,
			DisableAreaEffect = DisableAreaEffect,
			DisableCollectEffect = DisableCollectEffect
		};
	}
}
