using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITeleportTransitionInSeamlessType : ITeleportTransitionType
{
	protected new Aki.TDConfigMgr.Action.Fb.ITeleportTransitionInSeamlessType? FbInstance;

	protected new ITeleportTransitionInSeamlessType_SetValue? PocoInterface;

	private IFloorSettings _FloorSettingsCache;

	private bool _FloorSettingsInited;

	private ISeamlessTeleportFinishConfig _SeamlessTeleportFinishConfigCache;

	private bool _SeamlessTeleportFinishConfigInited;

	public override ETeleportTransitionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETeleportTransitionType.PlayMp4;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string EffectDaPath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EffectDaPath;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.EffectDaPath;
		}
		set
		{
			GetOrCreatePoco().EffectDaPath = value;
		}
	}

	public virtual float LeastTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LeastTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.LeastTime;
		}
		set
		{
			GetOrCreatePoco().LeastTime = value;
		}
	}

	public virtual float EffectExpandTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EffectExpandTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.EffectExpandTime;
		}
		set
		{
			GetOrCreatePoco().EffectExpandTime = value;
		}
	}

	public virtual float EffectCollapseTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EffectCollapseTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.EffectCollapseTime;
		}
		set
		{
			GetOrCreatePoco().EffectCollapseTime = value;
		}
	}

	public virtual string? SceneEffectDaPath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SceneEffectDaPath;
			}
			return PocoInterface?.SceneEffectDaPath;
		}
		set
		{
			GetOrCreatePoco().SceneEffectDaPath = value;
		}
	}

	public virtual string? TransitionWeatherDaPath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TransitionWeatherDaPath;
			}
			return PocoInterface?.TransitionWeatherDaPath;
		}
		set
		{
			GetOrCreatePoco().TransitionWeatherDaPath = value;
		}
	}

	public virtual IFloorSettings? FloorSettings
	{
		get
		{
			if (_FloorSettingsInited)
			{
				return _FloorSettingsCache;
			}
			_FloorSettingsInited = true;
			if (FbInstance != null)
			{
				_FloorSettingsCache = IFloorSettings.Create(FbInstance.FloorSettings);
			}
			else
			{
				_FloorSettingsCache = PocoInterface?.FloorSettings;
			}
			return _FloorSettingsCache;
		}
		set
		{
			GetOrCreatePoco().FloorSettings = value;
			_FloorSettingsInited = false;
		}
	}

	public virtual bool? IsTeleportInPlace
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsTeleportInPlace;
			}
			return PocoInterface?.IsTeleportInPlace;
		}
		set
		{
			GetOrCreatePoco().IsTeleportInPlace = value;
		}
	}

	public virtual List<EKeepMovementState>? KeepMovementStates
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.KeepMovementStates;
			}
			return PocoInterface?.KeepMovementStates;
		}
		set
		{
			GetOrCreatePoco().KeepMovementStates = value;
		}
	}

	public virtual ISeamlessTeleportFinishConfig? SeamlessTeleportFinishConfig
	{
		get
		{
			if (_SeamlessTeleportFinishConfigInited)
			{
				return _SeamlessTeleportFinishConfigCache;
			}
			_SeamlessTeleportFinishConfigInited = true;
			if (FbInstance != null)
			{
				_SeamlessTeleportFinishConfigCache = ISeamlessTeleportFinishConfig.Create(FbInstance.SeamlessTeleportFinishConfig);
			}
			else
			{
				_SeamlessTeleportFinishConfigCache = PocoInterface?.SeamlessTeleportFinishConfig;
			}
			return _SeamlessTeleportFinishConfigCache;
		}
		set
		{
			GetOrCreatePoco().SeamlessTeleportFinishConfig = value;
			_SeamlessTeleportFinishConfigInited = false;
		}
	}

	public virtual bool? IsNormalStreamingLoad
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsNormalStreamingLoad;
			}
			return PocoInterface?.IsNormalStreamingLoad;
		}
		set
		{
			GetOrCreatePoco().IsNormalStreamingLoad = value;
		}
	}

	private ITeleportTransitionInSeamlessType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITeleportTransitionInSeamlessType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITeleportTransitionInSeamlessType_SetValue());
	}

	public static ITeleportTransitionInSeamlessType Create(Aki.TDConfigMgr.Action.Fb.ITeleportTransitionInSeamlessType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITeleportTransitionInSeamlessType
		{
			FbInstance = instance
		};
	}

	public static ITeleportTransitionInSeamlessType CreateFromSetValue(ITeleportTransitionInSeamlessType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITeleportTransitionInSeamlessType
		{
			PocoInterface = value
		};
	}

	public new ITeleportTransitionInSeamlessType_SetValue ToSetValue()
	{
		return new ITeleportTransitionInSeamlessType_SetValue
		{
			Type = Type,
			EffectDaPath = EffectDaPath,
			LeastTime = LeastTime,
			EffectExpandTime = EffectExpandTime,
			EffectCollapseTime = EffectCollapseTime,
			SceneEffectDaPath = SceneEffectDaPath,
			TransitionWeatherDaPath = TransitionWeatherDaPath,
			FloorSettings = FloorSettings,
			IsTeleportInPlace = IsTeleportInPlace,
			KeepMovementStates = KeepMovementStates,
			SeamlessTeleportFinishConfig = SeamlessTeleportFinishConfig,
			IsNormalStreamingLoad = IsNormalStreamingLoad
		};
	}
}
