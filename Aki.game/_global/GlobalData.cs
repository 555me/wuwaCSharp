using System;
using AkiClient.Game.Aki.Core;
using AkiClient.Game.Aki.Core.Fight.Manager;
using AkiClient.Game.Aki.UI.Manager;
using CSharpScript.Game.Common.Event;
using UnrealEngine;
using UnrealEngine.Extension;

public class GlobalData : IStaticVariableResetter
{
	private static bool IsEditor;

	private static EKuroUI3DState UiSceneState;

	private static BP_MainGameInstance_C? GameInstanceInternal;

	private static BP_EventManager_C? BpEventManagerInternal;

	private static BP_FightManager_C? BpFightManagerInternal;

	private static bool? NetworkState;

	private static bool? IsRunWithEditorConfig;

	public static CustomPromise? ClearSceneDone;

	public static bool IsUiSceneLoading
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Invalid comparison between Unknown and I4
			return (int)UiSceneState == 1;
		}
	}

	public static bool IsUiSceneOpen
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Invalid comparison between Unknown and I4
			return (int)UiSceneState == 2;
		}
	}

	public static bool IsPlayInEditor => IsEditor;

	public static BP_MainGameInstance_C? GameInstance => GameInstanceInternal;

	public static UWorld? World
	{
		get
		{
			BP_MainGameInstance_C? gameInstanceInternal = GameInstanceInternal;
			if (gameInstanceInternal == null)
			{
				return null;
			}
			return UObjectExtensions.GetWorld((UObject)(object)gameInstanceInternal);
		}
	}

	public static UKuroWaterDetectionSubsystem? WaterDetectionSubsystem => UKuroWaterDetectionSubsystem.Get((UObject)(object)World);

	public static BP_EventManager_C BpEventManager => BpEventManagerInternal;

	public static BP_FightManager_C BpFightManager => BpFightManagerInternal;

	public static bool IsEs3
	{
		get
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Invalid comparison between Unknown and I4
			return (int)UKuroRenderingRuntimeBPPluginBPLibrary.GetWorldFeatureLevel((UObject)(object)World) == 0;
		}
	}

	public static bool IsSm5
	{
		get
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Invalid comparison between Unknown and I4
			return (int)UKuroRenderingRuntimeBPPluginBPLibrary.GetWorldFeatureLevel((UObject)(object)World) == 1;
		}
	}

	public static bool IsSceneClearing => ClearSceneDone != null;

	static GlobalData()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UiSceneState = (EKuroUI3DState)0;
		IsEditor = false;
		GameInstanceInternal = null;
		BpEventManagerInternal = null;
		BpFightManagerInternal = null;
		NetworkState = null;
		IsRunWithEditorConfig = null;
		ClearSceneDone = null;
	}

	private GlobalData()
	{
	}

	public static void Init(UGameInstance gameInstance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		GameInstanceInternal = (BP_MainGameInstance_C)gameInstance;
		IsEditor = UKuroStaticLibrary.IsEditor((UObject)(object)UObjectExtensions.GetWorld((UObject)(object)gameInstance));
		BpEventManagerInternal = new BP_EventManager_C((UnrealUObject)(object)gameInstance, null, (EObjectFlags)0);
		BpFightManagerInternal = new BP_FightManager_C((UnrealUObject)(object)gameInstance, null, (EObjectFlags)0);
	}

	public static void SetUiState(EKuroUI3DState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (UiSceneState != state)
		{
			UiSceneState = state;
			EventSystem.Instance.Emit<EKuroUI3DState>(EEventName.OnGlobalUiSceneStateChanged, state);
		}
	}

	public static bool Networking()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		if (NetworkState.HasValue)
		{
			return NetworkState.Value;
		}
		NetworkState = (int)TEnumAsByte<EKuroNetMode>.op_Implicit(AActor.GetKuroNetMode()) == 1;
		return NetworkState.Value;
	}

	public static bool IsRunWithEditorStartConfig()
	{
		if (IsRunWithEditorConfig.HasValue)
		{
			return IsRunWithEditorConfig.Value;
		}
		_ = IsPlayInEditor;
		IsRunWithEditorConfig = false;
		return IsRunWithEditorConfig.Value;
	}
}
