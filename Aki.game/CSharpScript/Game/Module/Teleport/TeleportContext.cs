using System;
using System.Runtime.CompilerServices;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.SeamlessTravel;
using UnrealEngine;

namespace CSharpScript.Game.Module.Teleport;

public class TeleportContext : ITeleportContext, IStaticVariableResetter
{
	public TeleportCore TeleportCore;

	public TeleportTransitionHelper TeleportTransitionHelper;

	public TeleportStreamingHelper TeleportStreamingHelper;

	public TeleportSeamlessHelper? TeleportSeamlessHelper;

	private static int TeleportContextIdHandler;

	public int TeleportContextId;

	public Entity? TeleportEntity;

	public TimerHandle? CheckStreamingCompletedTimerId;

	private readonly GameModePromise? StreamingCompletedInternal;

	private readonly GameModePromise? VoxelStreamingCompletedInternal;

	private readonly GameModePromise? TeleportFinishRequestInternal;

	private readonly GameModePromise? CgTeleportCompletedInternal;

	private readonly GameModePromise? TeleportWaitRequestInternal;

	public bool? Seamless = false;

	public bool ForceInGameLoadMode;

	public bool IsInSeamlessTeleport;

	public SeamlessTravelContext? SeamlessConfig;

	public bool UseTreadmill;

	public SeamlessTravelTreadmill? Treadmill;

	public bool UseKeepKite;

	public SeamlessTravelKeepKite? KeepKite;

	public bool UseKeepMovementMode;

	public SeamlessTravelKeepMovementMode? KeepMovementMode;

	public SeamlessTravelPostProcess? PostProcess;

	public SeamlessTravelScreenEffect? ScreenEffect;

	public SeamlessTravelSceneEffect? SceneEffect;

	public TimerHandle? SeamlessEndHandle;

	public GameModePromise? ScreenEffectStarted;

	public GameModePromise? ScreenEffectEnded;

	public GameModePromise? SceneEffectStarted;

	public GameModePromise? SceneEffectEnded;

	public GameModePromise? LeastTimeFinished;

	public GameModePromise? TreadmillLoaded;

	public GameModePromise? TreadmillAppeared;

	public GameModePromise? TreadmillDisappeared;

	public GameModePromise? PostProcessBlendedIn;

	public GameModePromise? PostProcessBlendedOut;

	public GameModePromise? KiteAppeared;

	public string ClientReason { get; set; }

	public FVectorDouble TargetPosition
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public ETeleportMode? TeleportMode { get; set; }

	public IRotator? TargetRotation { get; set; }

	public IVector? TargetGravityDirect { get; set; }

	public IVector? TargetSpeed { get; set; }

	public Nullable ServerReason { get; set; }

	public TransitionOptionPb? Option { get; set; }

	public int? TransitionConfigId { get; set; }

	public ITeleportTransitionType? TransitionConfig { get; set; }

	public bool? NeedRestoreCamera { get; set; } = true;

	public GameCtxPb? GameCtx { get; set; }

	public Entity? ElevatorEntity { get; set; }

	public bool? DisableAutoFade { get; set; } = false;

	public bool? IsBanMapSound { get; set; } = false;

	public int? TeleportCfgId { get; set; }

	public bool? NeedRequestToServer { get; set; } = true;

	public bool? NeedWaitStreaming { get; set; } = true;

	public bool? KeepCameraRelativeRotation { get; set; } = false;

	public bool? KeepSpeedRelativeRotation { get; set; } = false;

	public GameModePromise? StreamingCompleted => StreamingCompletedInternal;

	public GameModePromise? VoxelStreamingCompleted => VoxelStreamingCompletedInternal;

	public GameModePromise? TeleportFinishRequest => TeleportFinishRequestInternal;

	public GameModePromise? CgTeleportCompleted => CgTeleportCompletedInternal;

	public GameModePromise? TeleportWaitRequest => TeleportWaitRequestInternal;

	public TeleportContext(ITeleportContext contextParams)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Invalid comparison between Unknown and I4
		ClientReason = contextParams.ClientReason;
		TargetPosition = contextParams.TargetPosition;
		TeleportMode = contextParams.TeleportMode ?? ETeleportMode.Auto;
		TargetRotation = contextParams.TargetRotation;
		TargetGravityDirect = contextParams.TargetGravityDirect;
		TargetSpeed = contextParams.TargetSpeed;
		ServerReason = contextParams.ServerReason;
		Option = contextParams.Option;
		TransitionConfigId = contextParams.TransitionConfigId;
		TransitionConfig = ((TransitionConfigId.HasValue && TransitionConfigId > 0) ? TeleportModel.Instance.ParseTransitionConfig(TransitionConfigId.Value) : null);
		TeleportCfgId = contextParams.TeleportCfgId;
		GameCtx = contextParams.GameCtx;
		if (contextParams.NeedRestoreCamera == true)
		{
			NeedRestoreCamera = contextParams.NeedRestoreCamera;
		}
		ITeleportTransitionType? transitionConfig = TransitionConfig;
		if (transitionConfig != null && (int)transitionConfig.Type == 3)
		{
			SeamlessConfig = new SeamlessTravelContext();
			SeamlessTravelContext? seamlessConfig = SeamlessConfig;
			ITeleportTransitionType? transitionConfig2 = TransitionConfig;
			seamlessConfig.ParseParamsByConfig((ITeleportTransitionInSeamlessType)(object)((transitionConfig2 is ITeleportTransitionInSeamlessType) ? transitionConfig2 : null));
			ITeleportTransitionType? transitionConfig3 = TransitionConfig;
			ForceInGameLoadMode = ((ITeleportTransitionInSeamlessType)((transitionConfig3 is ITeleportTransitionInSeamlessType) ? transitionConfig3 : null)).IsNormalStreamingLoad == true;
			Seamless = true;
		}
		else
		{
			TransitionOptionPb? option = contextParams.Option;
			if (((option != null) ? option.TransitionInSeamless : null) != null)
			{
				SeamlessConfig = new SeamlessTravelContext();
				SeamlessConfig.ParseParamsByProto(Option.TransitionInSeamless);
				ForceInGameLoadMode = Option.TransitionInSeamless.NormalStreamingLoad;
				Seamless = true;
			}
		}
		if (contextParams.NeedRequestToServer.HasValue)
		{
			NeedRequestToServer = contextParams.NeedRequestToServer;
		}
		if (contextParams.NeedWaitStreaming.HasValue)
		{
			NeedWaitStreaming = contextParams.NeedWaitStreaming;
		}
		if (contextParams.DisableAutoFade.HasValue)
		{
			DisableAutoFade = contextParams.DisableAutoFade;
		}
		if (contextParams.IsBanMapSound.HasValue)
		{
			IsBanMapSound = contextParams.IsBanMapSound;
		}
		if (contextParams.KeepCameraRelativeRotation.HasValue)
		{
			KeepCameraRelativeRotation = contextParams.KeepCameraRelativeRotation;
		}
		if (contextParams.KeepSpeedRelativeRotation.HasValue)
		{
			KeepSpeedRelativeRotation = contextParams.KeepSpeedRelativeRotation;
		}
		if (contextParams.ElevatorEntity != null)
		{
			ElevatorEntity = contextParams.ElevatorEntity;
		}
		StreamingCompletedInternal = new GameModePromise();
		VoxelStreamingCompletedInternal = new GameModePromise();
		TeleportFinishRequestInternal = new GameModePromise();
		CgTeleportCompletedInternal = new GameModePromise();
		TeleportWaitRequestInternal = new GameModePromise();
		TeleportCore = new TeleportCore(this);
		TeleportTransitionHelper = new TeleportTransitionHelper(this);
		TeleportStreamingHelper = new TeleportStreamingHelper(this);
		if (Seamless == true)
		{
			TeleportSeamlessHelper = new TeleportSeamlessHelper(this);
			if (KeepCameraRelativeRotation.HasValue)
			{
				KeepCameraRelativeRotation = true;
			}
		}
	}

	public static TeleportContext CreateContext(ITeleportContext contextParams)
	{
		TeleportContext teleportContext = new TeleportContext(contextParams);
		TeleportContextIdHandler++;
		teleportContext.TeleportContextId = TeleportContextIdHandler;
		return teleportContext;
	}

	public void InitSeamlessContext()
	{
		ScreenEffectStarted = new GameModePromise();
		ScreenEffectEnded = new GameModePromise();
		SceneEffectStarted = new GameModePromise();
		SceneEffectEnded = new GameModePromise();
		LeastTimeFinished = new GameModePromise();
		TreadmillLoaded = new GameModePromise();
		TreadmillAppeared = new GameModePromise();
		TreadmillDisappeared = new GameModePromise();
		PostProcessBlendedIn = new GameModePromise();
		PostProcessBlendedOut = new GameModePromise();
		KiteAppeared = new GameModePromise();
	}

	static TeleportContext()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		TeleportContextIdHandler = 0;
	}

	public static void ResetStaticDefaultValue()
	{
		TeleportContextIdHandler = 0;
	}
}
