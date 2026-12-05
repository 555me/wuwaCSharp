using System;
using AkiClient.Game.Aki.Render.RuntimeBP.DecalShadow;
using AkiClient.Game.Aki.Render.RuntimeBP.RenderData;
using AkiClient.Game.Aki.Render.RuntimeBP.Scene.LensFlare;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Weather;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class RenderDataManager : Singleton
{
	public bool Valid;

	protected UMaterialParameterCollection? GlobalShaderParameters;

	protected UMaterialParameterCollection? SceneInteractionMaterialParameterCollection;

	protected UMaterialParameterCollection? UiShowBrightnessMaterialParameterCollection;

	protected UMaterialParameterCollection? UiShowColorSettingMaterialParameterCollection;

	protected UMaterialParameterCollection? EyesParameterMaterialParameterCollection;

	protected UMaterialParameterCollection? GroundFogMaskMaterialParameterCollection;

	protected UMaterialParameterCollection? SceneCaptureParameterCollection;

	protected UMaterialParameterCollection? MpcForGameplayParameterCollection;

	protected PDA_ModelLensFlareConfig_C? GlobalLensFlareConfig;

	protected PDA_DecalShadowConfig_C? GlobalDecalShadowConfig;

	protected Vector? PreviousCharacterPosition;

	protected Vector? CurrentCharacterPosition;

	protected Vector? PreviousCharacterPositionWithOffset;

	protected Vector? CurrentCharacterPositionWithOffset;

	protected Vector? CurrentCharacterWeaponPositionWithOffset;

	protected Vector? CurrentCharacterForward;

	protected Vector? CurrentCameraPosition;

	protected Vector? CurrentCameraPositionWithOffset;

	protected Vector? CurrentCameraForward;

	protected ECharMoveState? CurrentPlayerMoveState;

	protected double SceneTime;

	protected Nullable TempColor;

	protected bool WriteTimeToCollection = true;

	protected bool IsInUiScene;

	protected UPhysicalMaterial? GlobalFootstepMaterial;

	protected bool PlayerInGrass;

	protected UMaterialInterface? EmptyMaterial;

	protected bool PlayerInCave;

	protected bool PlayerVoxelStateDirty = true;

	protected bool ForbidWeather;

	protected Vector CachedGravityDirect = Vector.Create(0.0, 0.0, -1.0);

	private const int MinutesInHour = 60;

	private const float AudioParameterUpdateInterval = 1f;

	private double AudioParameterUpdateCounter;

	private float CachedAudioParameterRainIntensity;

	private float CachedAudioParameterSnowIntensity;

	private float CachedAudioParameterWindIntensity;

	private static RenderDataManager? _instance;

	public static RenderDataManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new RenderDataManager();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	private void OnGlobalFootstepMaterialChange(UPhysicalMaterial? material)
	{
		GlobalFootstepMaterial = material;
		EventSystem.Instance.Emit<UPhysicalMaterial>(EEventName.OnGlobalFootstepMaterialChange, material);
	}

	private void OnForbidWeatherStateChange(bool bForbidWeather)
	{
		ForbidWeather = bForbidWeather;
		WeatherModel.Instance.GetWorldWeatherActor().SetWeatherForbidden(bForbidWeather);
		EventSystem.Instance.Emit(EEventName.OnForbidWeatherStateChange, bForbidWeather);
		Log instance = Log.Instance;
		(string, object) reference = ("状态", bForbidWeather ? "禁用" : "启用");
		instance.Info((ELogModule)24, (ELogAuthor)26, "随机天气状态变化", new ReadOnlySpan<(string, object)>(in reference));
	}

	public void SyncForbidWeather()
	{
		AActor globalGIActor = UKuroRenderingRuntimeBPPluginBPLibrary.GetGlobalGIActor((UObject)(object)GlobalData.World);
		AKuroGlobalGI val = (AKuroGlobalGI)(object)((globalGIActor is AKuroGlobalGI) ? globalGIActor : null);
		if (val != null)
		{
			ForbidWeather = val.bForbidWeather;
			WeatherModel.Instance.GetWorldWeatherActor().SetWeatherForbiddenImmediately(ForbidWeather);
			Log instance = Log.Instance;
			(string, object) reference = ("状态", ForbidWeather ? "禁用" : "启用");
			instance.Info((ELogModule)24, (ELogAuthor)91, "切图同步随机天气状态", new ReadOnlySpan<(string, object)>(in reference));
		}
	}

	protected override bool OnInit()
	{
		Init();
		return true;
	}

	private void Init()
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		Valid = false;
		LoadAssets();
		PreviousCharacterPosition = Vector.Create();
		CurrentCharacterPosition = Vector.Create();
		PreviousCharacterPositionWithOffset = Vector.Create();
		CurrentCharacterPositionWithOffset = Vector.Create();
		CurrentCharacterWeaponPositionWithOffset = Vector.Create();
		CurrentCharacterForward = Vector.Create();
		CurrentCameraPosition = Vector.Create();
		CurrentCameraPositionWithOffset = Vector.Create();
		CurrentCameraForward = Vector.Create();
		TempColor = new FLinearColor();
		WriteTimeToCollection = true;
		AKuroGlobalGI.BindEventGlobalFootstepMaterialUpdate(DelegateUtils.ToManualReleaseDelegate<FOnGlobalFootstepMaterialUpdateDelegate>((Delegate)new Action<UPhysicalMaterial>(OnGlobalFootstepMaterialChange)));
		AKuroGlobalGI.BindEventForbidWeatherStateChanged(DelegateUtils.ToManualReleaseDelegate<FOnForbidWeatherStateChangedDelegate>((Delegate)new Action<bool>(OnForbidWeatherStateChange)));
	}

	public float GetRainIntensity()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (GlobalData.World != null && GlobalShaderParameters != null)
		{
			return UKismetMaterialLibrary.GetScalarParameterValue((UObject)(object)GlobalData.World, GlobalShaderParameters, RenderConfig.GlobalRainIntensity);
		}
		return 0f;
	}

	public float GetSnowIntensity()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (GlobalData.World != null && GlobalShaderParameters != null)
		{
			return UKismetMaterialLibrary.GetScalarParameterValue((UObject)(object)GlobalData.World, GlobalShaderParameters, RenderConfig.GlobalSnowIntensity);
		}
		return 0f;
	}

	public float GetWindIntensity()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (GlobalData.World != null && GlobalShaderParameters != null)
		{
			return UKismetMaterialLibrary.GetScalarParameterValue((UObject)(object)GlobalData.World, GlobalShaderParameters, RenderConfig.GlobalWindSpeed);
		}
		return 0f;
	}

	public void SetGrassAo(float strength)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (GlobalData.World != null && GlobalShaderParameters != null)
		{
			UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)GlobalData.World, GlobalShaderParameters, RenderConfig.GlobalGrassAO, strength);
		}
	}

	public Vector? GetMainLightVector(UObject? worldContextObject = null)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		UObject val = (UObject)(((object)worldContextObject) ?? ((object)GlobalData.World));
		if (val != null && GlobalShaderParameters != null)
		{
			FLinearColor vectorParameterValue = UKismetMaterialLibrary.GetVectorParameterValue(val, GlobalShaderParameters, RenderConfig.GlobalMainLightVector);
			return Vector.Create((double)vectorParameterValue.R, (double)vectorParameterValue.G, (double)vectorParameterValue.B);
		}
		return null;
	}

	public PDA_ModelLensFlareConfig_C? GetGlobalLensFlareConfig()
	{
		if (!Valid)
		{
			return null;
		}
		return GlobalLensFlareConfig;
	}

	public PDA_DecalShadowConfig_C? GetGlobalDecalShadowConfig()
	{
		if (!Valid)
		{
			return null;
		}
		return GlobalDecalShadowConfig;
	}

	public Vector? GetCurrentCharacterPosition()
	{
		return CurrentCharacterPosition;
	}

	public Vector? GetPreviousCharacterPosition()
	{
		return PreviousCharacterPosition;
	}

	public Vector? GetCurrentCharacterPositionWithOffset()
	{
		return CurrentCharacterPositionWithOffset;
	}

	public Vector? GetCurrentCharacterWeaponPositionWithOffset()
	{
		return CurrentCharacterWeaponPositionWithOffset;
	}

	public Vector? GetPreviousCharacterPositionWithOffset()
	{
		return PreviousCharacterPositionWithOffset;
	}

	public Vector? GetCurrentCharacterForward()
	{
		return CurrentCharacterForward;
	}

	public Vector? GetCurrentCameraPosition()
	{
		return CurrentCameraPosition;
	}

	public Vector? GetCurrentCameraPositionWithOffset()
	{
		return CurrentCameraPosition;
	}

	public Vector? GetCurrentCameraForward()
	{
		return CurrentCameraForward;
	}

	public UMaterialParameterCollection? GetGlobalShaderParameters()
	{
		return GlobalShaderParameters;
	}

	public UMaterialParameterCollection? GetSceneInteractionMaterialParameterCollection()
	{
		return SceneInteractionMaterialParameterCollection;
	}

	public UMaterialParameterCollection? GetUiShowBrightnessMaterialParameterCollection()
	{
		return UiShowBrightnessMaterialParameterCollection;
	}

	public UMaterialParameterCollection? GetUiShowColorSettingMaterialParameterCollection()
	{
		return UiShowColorSettingMaterialParameterCollection;
	}

	public UMaterialParameterCollection? GetEyesParameterMaterialParameterCollection()
	{
		return EyesParameterMaterialParameterCollection;
	}

	public UMaterialParameterCollection? GetGroundFogMaskMaterialParameterCollection()
	{
		return GroundFogMaskMaterialParameterCollection;
	}

	public UMaterialParameterCollection? GetSceneCaptureParameterCollection()
	{
		return SceneCaptureParameterCollection;
	}

	public UMaterialParameterCollection? GetMpcForGameplayParameterCollection()
	{
		return MpcForGameplayParameterCollection;
	}

	public bool GetPlayerInGrass()
	{
		UpdateVoxelState();
		return PlayerInGrass;
	}

	public bool GetPlayerInCave()
	{
		UpdateVoxelState();
		return PlayerInCave;
	}

	private void UpdateVoxelState()
	{
		if (PlayerVoxelStateDirty)
		{
			AActor globalGIActor = UKuroRenderingRuntimeBPPluginBPLibrary.GetGlobalGIActor((UObject)(object)GlobalData.World);
			AKuroGlobalGI val = (AKuroGlobalGI)(object)((globalGIActor is AKuroGlobalGI) ? globalGIActor : null);
			if (val != null)
			{
				PlayerInGrass = val.bPlayerInGrass;
				PlayerInCave = val.bPlayerInCave;
				PlayerVoxelStateDirty = false;
			}
		}
	}

	public double GetSceneTime()
	{
		return SceneTime;
	}

	public UPhysicalMaterial? GetGlobalFootstepMaterial()
	{
		return GlobalFootstepMaterial;
	}

	public UMaterialInterface? GetEmptyMaterial()
	{
		return EmptyMaterial;
	}

	public void SetWriteTime(bool enable)
	{
		WriteTimeToCollection = enable;
	}

	public void SetIsPlayerMale(bool isMale)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (SceneInteractionMaterialParameterCollection != null && GlobalData.World != null)
		{
			UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)GlobalData.World, SceneInteractionMaterialParameterCollection, RenderConfig.IsPlayerMale, isMale ? 1f : 0f);
		}
	}

	public void TickForce(float delta)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		if (!Valid)
		{
			return;
		}
		PlayerVoxelStateDirty = true;
		UWorld world = GlobalData.World;
		APlayerCameraManager characterCameraManager = Global.CharacterCameraManager;
		if (characterCameraManager != null && ((UnrealObject)characterCameraManager).IsValid())
		{
			FVectorDouble val = ((AActor)characterCameraManager).D_K2_GetActorLocation();
			FVector val2 = ((AActor)characterCameraManager).K2_GetActorLocation();
			FVector actorForwardVector = ((AActor)characterCameraManager).GetActorForwardVector();
			Vector? currentCameraPosition = CurrentCameraPosition;
			if (currentCameraPosition != null)
			{
				currentCameraPosition.FromUeVector(ref val);
			}
			Vector? currentCameraPositionWithOffset = CurrentCameraPositionWithOffset;
			if (currentCameraPositionWithOffset != null)
			{
				currentCameraPositionWithOffset.FromUeVector(ref val2);
			}
			Vector? currentCameraForward = CurrentCameraForward;
			if (currentCameraForward != null)
			{
				currentCameraForward.FromUeVector(ref actorForwardVector);
			}
			if (world != null && GlobalShaderParameters != null)
			{
				UMaterialParameterCollection? globalShaderParameters = GlobalShaderParameters;
				FName globalCameraPosAndRadius = RenderConfig.GlobalCameraPosAndRadius;
				FLinearColor val3 = new FLinearColor(val2.X, val2.Y, val2.Z, 0f);
				UKismetMaterialLibrary.SetVectorParameterValue((UObject)(object)world, globalShaderParameters, globalCameraPosAndRadius, ref val3);
			}
			bool flag = Info.Instance.IsGameRunning() && (GlobalData.IsUiSceneOpen || GlobalData.IsUiSceneLoading);
			if (flag != IsInUiScene)
			{
				IsInUiScene = flag;
				OnUiSceneStateChange();
			}
		}
	}

	public void Tick(float delta)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Invalid comparison between Unknown and I4
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0437: Unknown result type (might be due to invalid IL or missing references)
		//IL_0442: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		if (!Valid)
		{
			return;
		}
		double audioParameters = (double)delta * TimeUtil.Instance.Millisecond;
		UWorld world = GlobalData.World;
		APawn pawnOrSpectator = Global.PawnOrSpectator;
		if (pawnOrSpectator == null || !((UnrealObject)pawnOrSpectator).IsValid())
		{
			return;
		}
		FVectorDouble val = ((AActor)pawnOrSpectator).D_K2_GetActorLocation();
		FVector val2 = ((AActor)pawnOrSpectator).K2_GetActorLocation();
		FVector actorForwardVector = ((AActor)pawnOrSpectator).GetActorForwardVector();
		TArray<UActorComponent> val3 = ((AActor)pawnOrSpectator).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
		if (val3.Num() > 0)
		{
			UActorComponent val4 = val3.Get(0);
			USkeletalMeshComponent val5 = (USkeletalMeshComponent)(object)((val4 is USkeletalMeshComponent) ? val4 : null);
			if (val5 != null && ((UnrealObject)val5).IsValid())
			{
				try
				{
					FName val6 = new FName("WeaponProp05");
					FVector socketLocation = ((USceneComponent)val5).GetSocketLocation(val6);
					Vector? currentCharacterWeaponPositionWithOffset = CurrentCharacterWeaponPositionWithOffset;
					if (currentCharacterWeaponPositionWithOffset != null)
					{
						currentCharacterWeaponPositionWithOffset.FromUeVector(ref socketLocation);
					}
				}
				catch
				{
					Vector? currentCharacterWeaponPositionWithOffset2 = CurrentCharacterWeaponPositionWithOffset;
					if (currentCharacterWeaponPositionWithOffset2 != null)
					{
						currentCharacterWeaponPositionWithOffset2.FromUeVector(ref val2);
					}
				}
			}
		}
		else
		{
			Vector? currentCharacterWeaponPositionWithOffset3 = CurrentCharacterWeaponPositionWithOffset;
			if (currentCharacterWeaponPositionWithOffset3 != null)
			{
				currentCharacterWeaponPositionWithOffset3.FromUeVector(ref val2);
			}
		}
		Vector? previousCharacterPosition = PreviousCharacterPosition;
		if (previousCharacterPosition != null)
		{
			previousCharacterPosition.Set(CurrentCharacterPosition?.X ?? 0.0, CurrentCharacterPosition?.Y ?? 0.0, CurrentCharacterPosition?.Z ?? 0.0);
		}
		Vector? previousCharacterPositionWithOffset = PreviousCharacterPositionWithOffset;
		if (previousCharacterPositionWithOffset != null)
		{
			previousCharacterPositionWithOffset.Set(CurrentCharacterPositionWithOffset?.X ?? 0.0, CurrentCharacterPositionWithOffset?.Y ?? 0.0, CurrentCharacterPositionWithOffset?.Z ?? 0.0);
		}
		Vector? currentCharacterPosition = CurrentCharacterPosition;
		if (currentCharacterPosition != null)
		{
			currentCharacterPosition.FromUeVector(ref val);
		}
		Vector? currentCharacterPositionWithOffset = CurrentCharacterPositionWithOffset;
		if (currentCharacterPositionWithOffset != null)
		{
			currentCharacterPositionWithOffset.FromUeVector(ref val2);
		}
		Vector? currentCharacterForward = CurrentCharacterForward;
		if (currentCharacterForward != null)
		{
			currentCharacterForward.FromUeVector(ref actorForwardVector);
		}
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		object obj2;
		if (baseCharacter == null)
		{
			obj2 = null;
		}
		else
		{
			CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
			if (characterActorComponent == null)
			{
				obj2 = null;
			}
			else
			{
				Entity entity = ((EntityComponent)characterActorComponent).Entity;
				obj2 = ((entity != null) ? entity.GetComponent<CharacterUnifiedStateComponent>() : null);
			}
		}
		CurrentPlayerMoveState = ((BaseUnifiedStateComponent)obj2)?.MoveState;
		bool flag = CurrentPlayerMoveState.HasValue && CurrentPlayerMoveState < ECharMoveState.NormalClimb;
		if (world != null && GlobalShaderParameters != null)
		{
			UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)world, GlobalShaderParameters, RenderConfig.GlobalCharacterOnGround, flag ? 1f : 0f);
		}
		SetTempColor(PreviousCharacterPositionWithOffset);
		if (world != null && GlobalShaderParameters != null && TempColor.HasValue)
		{
			UMaterialParameterCollection? globalShaderParameters = GlobalShaderParameters;
			FName globalCharacterPreviousWP = RenderConfig.GlobalCharacterPreviousWP;
			FLinearColor value = TempColor.Value;
			UKismetMaterialLibrary.SetVectorParameterValue((UObject)(object)world, globalShaderParameters, globalCharacterPreviousWP, ref value);
		}
		SetTempColor(CurrentCharacterForward);
		if (world != null && GlobalShaderParameters != null && TempColor.HasValue)
		{
			UMaterialParameterCollection? globalShaderParameters2 = GlobalShaderParameters;
			FName globalCharacterWorldForwardDirection = RenderConfig.GlobalCharacterWorldForwardDirection;
			FLinearColor value = TempColor.Value;
			UKismetMaterialLibrary.SetVectorParameterValue((UObject)(object)world, globalShaderParameters2, globalCharacterWorldForwardDirection, ref value);
		}
		SetTempColor(CurrentCharacterWeaponPositionWithOffset);
		if (world != null && GlobalShaderParameters != null && TempColor.HasValue)
		{
			UMaterialParameterCollection? globalShaderParameters3 = GlobalShaderParameters;
			FName globalCharacterWeaponPosition = RenderConfig.GlobalCharacterWeaponPosition;
			FLinearColor value = TempColor.Value;
			UKismetMaterialLibrary.SetVectorParameterValue((UObject)(object)world, globalShaderParameters3, globalCharacterWeaponPosition, ref value);
		}
		if ((int)GameModeModel.Instance.InstanceType == 1)
		{
			SceneTime = TimeOfDayModel.Instance.GameTime.Minute;
		}
		if (WriteTimeToCollection)
		{
			int num = (int)Math.Floor(SceneTime / 60.0);
			if (world != null && GlobalShaderParameters != null)
			{
				UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)world, GlobalShaderParameters, RenderConfig.GlobalTimeHour, (float)num);
				UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)world, GlobalShaderParameters, RenderConfig.GlobalTimeMinutes, (float)SceneTime - (float)(num * 60));
			}
		}
		TsBaseCharacter? baseCharacter2 = Global.BaseCharacter;
		object obj3;
		if (baseCharacter2 == null)
		{
			obj3 = null;
		}
		else
		{
			CharacterActorComponent? characterActorComponent2 = baseCharacter2.CharacterActorComponent;
			if (characterActorComponent2 == null)
			{
				obj3 = null;
			}
			else
			{
				Entity entity2 = ((EntityComponent)characterActorComponent2).Entity;
				obj3 = ((entity2 != null) ? entity2.GetComponent<BaseMoveComponent>() : null);
			}
		}
		BaseMoveComponent baseMoveComponent = (BaseMoveComponent)obj3;
		if (baseMoveComponent != null)
		{
			Vector gravityDirect = baseMoveComponent.GravityDirect;
			if (!gravityDirect.Equals(CachedGravityDirect, 9.999999747378752E-05))
			{
				SetTempColor(gravityDirect);
				if (world != null && GlobalShaderParameters != null && TempColor.HasValue)
				{
					UMaterialParameterCollection? globalShaderParameters4 = GlobalShaderParameters;
					FName gravityDirection = RenderConfig.GravityDirection;
					FLinearColor value = TempColor.Value;
					UKismetMaterialLibrary.SetVectorParameterValue((UObject)(object)world, globalShaderParameters4, gravityDirection, ref value);
				}
				CachedGravityDirect.DeepCopy(gravityDirect);
			}
		}
		SetAudioParameters(audioParameters);
	}

	protected void LoadAssets()
	{
		ResourceSystem.Instance.LoadAsync<PDA_GlobalRenderDataReference_C>("/Game/Aki/Render/Data/DA_GlobalRenderDataReference.DA_GlobalRenderDataReference", (Action<PDA_GlobalRenderDataReference_C, string>)((PDA_GlobalRenderDataReference_C? result, string _) =>
		{
			if (result == null || !((UnrealObject)result).IsValid())
			{
				Log.Instance.Error((ELogModule)24, (ELogAuthor)26, "RenderDataManager缺失全局配置文件", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				Valid = true;
				GlobalShaderParameters = result.GlobalShaderParameters;
				UMaterialParameterCollection? globalShaderParameters = GlobalShaderParameters;
				if (globalShaderParameters == null || !((UnrealObject)globalShaderParameters).IsValid())
				{
					Log.Instance.Error((ELogModule)24, (ELogAuthor)33, "缺失全局材质参数文件", default(ReadOnlySpan<(string, object)>));
				}
				SceneInteractionMaterialParameterCollection = result.SceneInteractionShaderParameters;
				UMaterialParameterCollection? sceneInteractionMaterialParameterCollection = SceneInteractionMaterialParameterCollection;
				if (sceneInteractionMaterialParameterCollection == null || !((UnrealObject)sceneInteractionMaterialParameterCollection).IsValid())
				{
					Log.Instance.Error((ELogModule)24, (ELogAuthor)33, "缺失交互物着色器参数文件", default(ReadOnlySpan<(string, object)>));
				}
				GlobalLensFlareConfig = result.GlobalLensFlareConfig;
				PDA_ModelLensFlareConfig_C? globalLensFlareConfig = GlobalLensFlareConfig;
				if (globalLensFlareConfig == null || !((UnrealObject)globalLensFlareConfig).IsValid())
				{
					Log.Instance.Error((ELogModule)24, (ELogAuthor)33, "缺失LensFlare配置文件", default(ReadOnlySpan<(string, object)>));
				}
				UiShowBrightnessMaterialParameterCollection = result.MPC_ShowBrightness;
				UMaterialParameterCollection? uiShowBrightnessMaterialParameterCollection = UiShowBrightnessMaterialParameterCollection;
				if (uiShowBrightnessMaterialParameterCollection == null || !((UnrealObject)uiShowBrightnessMaterialParameterCollection).IsValid())
				{
					Log.Instance.Error((ELogModule)24, (ELogAuthor)33, "缺失UI_ShowBrightness配置文件", default(ReadOnlySpan<(string, object)>));
				}
				UiShowColorSettingMaterialParameterCollection = result.MPC_ShowColorSetting;
				UMaterialParameterCollection? uiShowColorSettingMaterialParameterCollection = UiShowColorSettingMaterialParameterCollection;
				if (uiShowColorSettingMaterialParameterCollection == null || !((UnrealObject)uiShowColorSettingMaterialParameterCollection).IsValid())
				{
					Log.Instance.Error((ELogModule)24, (ELogAuthor)75, "缺失UI_ShowColorSetting配置文件", default(ReadOnlySpan<(string, object)>));
				}
				GlobalDecalShadowConfig = result.DefaultDecalShadow;
				PDA_DecalShadowConfig_C? globalDecalShadowConfig = GlobalDecalShadowConfig;
				if (globalDecalShadowConfig == null || !((UnrealObject)globalDecalShadowConfig).IsValid())
				{
					Log.Instance.Error((ELogModule)24, (ELogAuthor)26, "缺失DecalShadow配置文件", default(ReadOnlySpan<(string, object)>));
				}
				EyesParameterMaterialParameterCollection = result.EyesParameters;
				UMaterialParameterCollection? eyesParameterMaterialParameterCollection = EyesParameterMaterialParameterCollection;
				if (eyesParameterMaterialParameterCollection == null || !((UnrealObject)eyesParameterMaterialParameterCollection).IsValid())
				{
					Log.Instance.Error((ELogModule)24, (ELogAuthor)26, "缺失EyesParameters配置文件", default(ReadOnlySpan<(string, object)>));
				}
				GroundFogMaskMaterialParameterCollection = result.MPC_GroundFogMask;
				UMaterialParameterCollection? groundFogMaskMaterialParameterCollection = GroundFogMaskMaterialParameterCollection;
				if (groundFogMaskMaterialParameterCollection == null || !((UnrealObject)groundFogMaskMaterialParameterCollection).IsValid())
				{
					Log.Instance.Error((ELogModule)24, (ELogAuthor)40, "缺失GroundFogMask配置文件", default(ReadOnlySpan<(string, object)>));
				}
				EmptyMaterial = result.EmptyMaterial;
				UMaterialInterface? emptyMaterial = EmptyMaterial;
				if (emptyMaterial == null || !((UnrealObject)emptyMaterial).IsValid())
				{
					Log.Instance.Error((ELogModule)24, (ELogAuthor)26, "缺失EmptyMaterial", default(ReadOnlySpan<(string, object)>));
				}
				SceneCaptureParameterCollection = result.MPC_SceneCaptureParameter;
				UMaterialParameterCollection? sceneCaptureParameterCollection = SceneCaptureParameterCollection;
				if (sceneCaptureParameterCollection == null || !((UnrealObject)sceneCaptureParameterCollection).IsValid())
				{
					Log.Instance.Error((ELogModule)24, (ELogAuthor)26, "缺失SceneCaptureParameter配置文件", default(ReadOnlySpan<(string, object)>));
				}
				MpcForGameplayParameterCollection = result.MPC_ForGameplayParameter;
				UMaterialParameterCollection? mpcForGameplayParameterCollection = MpcForGameplayParameterCollection;
				if (mpcForGameplayParameterCollection == null || !((UnrealObject)mpcForGameplayParameterCollection).IsValid())
				{
					Log.Instance.Error((ELogModule)24, (ELogAuthor)101, "缺失MPC_ForGameplayParameter配置文件", default(ReadOnlySpan<(string, object)>));
				}
			}
		}), 100, "js_undefined");
	}

	public void Destroy()
	{
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<UPhysicalMaterial>(OnGlobalFootstepMaterialChange));
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<bool>(OnForbidWeatherStateChange));
	}

	protected void SetAudioParameters(double deltaSeconds)
	{
		AudioParameterUpdateCounter -= deltaSeconds;
		if (!(AudioParameterUpdateCounter > 0.0))
		{
			AudioParameterUpdateCounter = 1.0;
			float rainIntensity = GetRainIntensity();
			float snowIntensity = GetSnowIntensity();
			float windIntensity = GetWindIntensity();
			if (!MathUtils.Instance.IsNearlyEqual((double)CachedAudioParameterRainIntensity, (double)rainIntensity, (double?)null))
			{
				AudioSystem.Instance.SetRtpcValue("amb_rain_intensity", rainIntensity / 5f, (Nullable)null);
				CachedAudioParameterRainIntensity = rainIntensity;
			}
			if (!MathUtils.Instance.IsNearlyEqual((double)CachedAudioParameterSnowIntensity, (double)snowIntensity, (double?)null))
			{
				AudioSystem.Instance.SetRtpcValue("amb_snow_intensity", snowIntensity / 5f, (Nullable)null);
				CachedAudioParameterSnowIntensity = snowIntensity;
			}
			if (!MathUtils.Instance.IsNearlyEqual((double)CachedAudioParameterWindIntensity, (double)windIntensity, (double?)null))
			{
				AudioSystem.Instance.SetRtpcValue("amb_wind_intensity", windIntensity / 10f, (Nullable)null);
				CachedAudioParameterWindIntensity = windIntensity;
			}
		}
	}

	private void SetTempColor(Vector? vector)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (TempColor.HasValue && vector != null)
		{
			TempColor = new FLinearColor((float)vector.X, (float)vector.Y, (float)vector.Z, TempColor.Value.A);
		}
	}

	private void OnUiSceneStateChange()
	{
		UKuroRenderingRuntimeBPPluginBPLibrary.SetClusteredStuffVisible((UObject)(object)GlobalData.World, !IsInUiScene);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		RenderDataManager? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static RenderDataManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
