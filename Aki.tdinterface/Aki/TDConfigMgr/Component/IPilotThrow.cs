using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPilotThrow : IHookInteractType
{
	protected new Aki.TDConfigMgr.Component.Fb.IPilotThrow? FbInstance;

	protected new IPilotThrow_SetValue? PocoInterface;

	private List<Aki.TDConfigMgr.Action.ActionInfo>? _HookActionsCache;

	private bool _HookActionsInited;

	private List<Aki.TDConfigMgr.Action.ActionInfo>? _ExitHookActionsCache;

	private bool _ExitHookActionsInited;

	private List<Aki.TDConfigMgr.Action.ActionInfo>? _FinishActionsCache;

	private bool _FinishActionsInited;

	private IClientHookActionConfig _ClientHookActionConfigCache;

	private bool _ClientHookActionConfigInited;

	private List<IPilotThrowTarget> _TargetListCache;

	private bool _TargetListInited;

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

	public virtual int TitanEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TitanEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TitanEntityId;
		}
		set
		{
			GetOrCreatePoco().TitanEntityId = value;
		}
	}

	public virtual float MinPitchAngle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MinPitchAngle;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.MinPitchAngle;
		}
		set
		{
			GetOrCreatePoco().MinPitchAngle = value;
		}
	}

	public virtual float DefaultPitchAngle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DefaultPitchAngle;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.DefaultPitchAngle;
		}
		set
		{
			GetOrCreatePoco().DefaultPitchAngle = value;
		}
	}

	public virtual float MaxPitchAngle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxPitchAngle;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.MaxPitchAngle;
		}
		set
		{
			GetOrCreatePoco().MaxPitchAngle = value;
		}
	}

	public virtual float MaxYawAngleDelta
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxYawAngleDelta;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.MaxYawAngleDelta;
		}
		set
		{
			GetOrCreatePoco().MaxYawAngleDelta = value;
		}
	}

	public virtual float FlySpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FlySpeed;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.FlySpeed;
		}
		set
		{
			GetOrCreatePoco().FlySpeed = value;
		}
	}

	public virtual float? Gravity
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Gravity;
			}
			return PocoInterface?.Gravity;
		}
		set
		{
			GetOrCreatePoco().Gravity = value;
		}
	}

	public virtual List<IPilotThrowTarget> TargetList
	{
		get
		{
			if (_TargetListInited)
			{
				return _TargetListCache;
			}
			_TargetListInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IPilotThrowTarget> targetList = FbInstance.TargetList;
				if (targetList != null)
				{
					_TargetListCache = new List<IPilotThrowTarget>(targetList.Count);
					for (int i = 0; i < targetList.Count; i++)
					{
						_TargetListCache.Add(IPilotThrowTarget.Create(targetList[i]));
					}
				}
			}
			else
			{
				_TargetListCache = PocoInterface?.TargetList;
			}
			return _TargetListCache;
		}
		set
		{
			GetOrCreatePoco().TargetList = value;
			_TargetListInited = false;
		}
	}

	public virtual EPilotThrowAutoThrowType? AutoThrowType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AutoThrowType;
			}
			return PocoInterface?.AutoThrowType;
		}
		set
		{
			GetOrCreatePoco().AutoThrowType = value;
		}
	}

	public virtual bool? IsAutoRide
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsAutoRide;
			}
			return PocoInterface?.IsAutoRide;
		}
		set
		{
			GetOrCreatePoco().IsAutoRide = value;
		}
	}

	public virtual bool? DisableInterrupt
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DisableInterrupt;
			}
			return PocoInterface?.DisableInterrupt;
		}
		set
		{
			GetOrCreatePoco().DisableInterrupt = value;
		}
	}

	private IPilotThrow_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPilotThrow 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPilotThrow_SetValue());
	}

	public static IPilotThrow Create(Aki.TDConfigMgr.Component.Fb.IPilotThrow? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPilotThrow
		{
			FbInstance = instance
		};
	}

	public static IPilotThrow CreateFromSetValue(IPilotThrow_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPilotThrow
		{
			PocoInterface = value
		};
	}

	public new IPilotThrow_SetValue ToSetValue()
	{
		return new IPilotThrow_SetValue
		{
			Type = Type,
			HookActions = HookActions,
			ExitHookActions = ExitHookActions,
			FinishActions = FinishActions,
			ClientHookActionConfig = ClientHookActionConfig,
			TitanEntityId = TitanEntityId,
			MinPitchAngle = MinPitchAngle,
			DefaultPitchAngle = DefaultPitchAngle,
			MaxPitchAngle = MaxPitchAngle,
			MaxYawAngleDelta = MaxYawAngleDelta,
			FlySpeed = FlySpeed,
			Gravity = Gravity,
			TargetList = TargetList,
			AutoThrowType = AutoThrowType,
			IsAutoRide = IsAutoRide,
			DisableInterrupt = DisableInterrupt
		};
	}
}
