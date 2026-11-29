using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMotorEjectHook : IHookInteractType
{
	protected new Aki.TDConfigMgr.Component.Fb.IMotorEjectHook? FbInstance;

	protected new IMotorEjectHook_SetValue? PocoInterface;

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

	public virtual float MaxEjectDistance
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxEjectDistance;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.MaxEjectDistance;
		}
		set
		{
			GetOrCreatePoco().MaxEjectDistance = value;
		}
	}

	public virtual float InterpSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InterpSpeed;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.InterpSpeed;
		}
		set
		{
			GetOrCreatePoco().InterpSpeed = value;
		}
	}

	public virtual IMotorAutoEjectConfigBase? AutoEjectConfig
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AutoEjectConfig;
			}
			return PocoInterface?.AutoEjectConfig;
		}
		set
		{
			GetOrCreatePoco().AutoEjectConfig = value;
		}
	}

	private IMotorEjectHook_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMotorEjectHook 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMotorEjectHook_SetValue());
	}

	public static IMotorEjectHook Create(Aki.TDConfigMgr.Component.Fb.IMotorEjectHook? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMotorEjectHook
		{
			FbInstance = instance
		};
	}

	public static IMotorEjectHook CreateFromSetValue(IMotorEjectHook_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMotorEjectHook
		{
			PocoInterface = value
		};
	}

	public new IMotorEjectHook_SetValue ToSetValue()
	{
		return new IMotorEjectHook_SetValue
		{
			Type = Type,
			HookActions = HookActions,
			ExitHookActions = ExitHookActions,
			FinishActions = FinishActions,
			ClientHookActionConfig = ClientHookActionConfig,
			MinPitchAngle = MinPitchAngle,
			DefaultPitchAngle = DefaultPitchAngle,
			MaxPitchAngle = MaxPitchAngle,
			MaxYawAngleDelta = MaxYawAngleDelta,
			MaxEjectDistance = MaxEjectDistance,
			InterpSpeed = InterpSpeed,
			AutoEjectConfig = AutoEjectConfig
		};
	}
}
