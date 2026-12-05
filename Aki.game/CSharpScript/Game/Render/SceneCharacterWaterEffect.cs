using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect.WaterInteraction;
using AkiClient.Game.Aki.Scene.Assets.PCG.BP_Tools.RippleSwim;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Utils;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class SceneCharacterWaterEffect
{
	private const int ONE_SECOND = 1000;

	private const float FLYEFFECT_VELOCITY_XY_OFFSET_SCALE = 0.3f;

	private const float FLYEFFECT_VELOCITY_XY_OFFSET_SCALE_MOTOR = 0.15f;

	private const float FLYEFFECT_RIPPLEWATER_XY_OFFSET_SCALE = 1.1f;

	private const float FLYEFFECT_SHORE_TRACE_START_OFFSET = 500f;

	private const float FLYEFFECT_SHORE_TRACE_END_OFFSET = -3000f;

	private const float WATER_NORMAL_DOT_CHECK = 0.2f;

	private const float MOTOR_EFFECT_SPEED_CLAMP = 100f;

	private const double MATERIAL_EFFECT_MAX_FOOT_DISTANCE = 100.0;

	private const double SHALLOW_SPLASH_VELOCITY_LEAD_TIME = 0.05;

	private const double SHALLOW_SPLASH_MAX_FORWARD_OFFSET = 50.0;

	private const string FLYWATER_MOTOR_SOARING = "/Game/Aki/Effect/EffectGroup/Common/Water/DA_Fx_Group_SI3_FlyWater_Gliding.DA_Fx_Group_SI3_FlyWater_Gliding";

	public PDA_WaterEffectConfigs_C? Config;

	public TsBaseCharacter? Owner;

	public CharacterUnifiedStateComponent? OwnerStateComponent;

	protected float OwnerHeight;

	public bool IsReady;

	protected EWaterEffectState State;

	protected WaterEffectSubConfig? CurrentSubConfig;

	protected WaterEffectSubConfig InWaterSubConfig = new WaterEffectSubConfig();

	protected TSoftObjectPtr<UEffectModelBase>? SwimIdleEffect;

	protected TSoftObjectPtr<UEffectModelBase>? SwimNormalEffect;

	protected TSoftObjectPtr<UEffectModelBase>? SwimFastEffect;

	protected Dictionary<UPhysicalMaterial, WaterEffectSubConfig> OnMaterialSubConfig = new Dictionary<UPhysicalMaterial, WaterEffectSubConfig>();

	protected int Handle;

	protected int AudioEffectHandle;

	protected TSoftObjectPtr<UEffectModelBase>? HandlePath;

	protected double CurrentSpeed;

	protected Vector CurrentVelocity = Vector.Create();

	protected double WadeMoveSearchSpeed;

	protected Vector CurrentWaterLocation = Vector.Create();

	protected Vector CurrentWaterNormal = Vector.Create();

	protected double CurrentWaterDepth;

	protected VelocityHistoryCache VelocityHistory = new VelocityHistoryCache();

	protected float CurrentToWaterHeight;

	protected int FlyWaterHandle;

	protected string FlyWaterEffectPath = "";

	protected bool IsTraceWater;

	protected bool IsBlackWave;

	protected FTransformDouble EmptyUeTransform = new FTransformDouble();

	protected BP_RippleSwim_C? RippleSwim;

	protected UTraceSphereElement? ShoreTraceElement;

	protected TraceHandle? ShoreTraceHandle;

	protected FAsyncTraceDelegate? ShoreTraceDelegate;

	protected int ShoreTraceTicker;

	protected bool IsTracedShore;

	protected bool IsMotorState;

	protected bool FindNoWaterPhysicalMaterial;

	protected FKuroEnviInteractionData? EIData;

	protected SceneCharacterVehicleEffect? VehicleEffect;

	private const string WET_STATE_TAG_NAME = "TA.表现.角色.状态效果.湿身";

	private const string BLACK_RAIN_TAG_NAME = "TA.表现.角色.状态效果.下黑雨";

	private const string GLOBAL_SHADER_PARAMETERS_MPC_PATH = "/Game/Aki/Render/Data/MPC_GlobalShaderParameters.MPC_GlobalShaderParameters";

	private const string BLACK_RAIN_MPC_PARAM_NAME = "CharWetRenderBlackRainInt";

	protected UKuroCharWetControllerComponent? WetController;

	protected int WetStateTagId;

	protected bool LastWetStateTagActive;

	protected int BlackRainTagId;

	protected bool LastBlackRainActive;

	protected UMaterialParameterCollection? CharWetMPC;

	protected FName BlackRainParamName = FName.NAME_None;

	public bool IsEnabled;

	public void Start(TsBaseCharacter owner)
	{
		if (Config == null || !((UnrealObject)Config).IsValid() || !((UnrealObject)owner).IsValid())
		{
			return;
		}
		Owner = owner;
		OwnerHeight = ((((ACharacter)Owner).CapsuleComponent != null) ? (((ACharacter)Owner).CapsuleComponent.CapsuleHalfHeight * 2f) : 0f);
		InWaterSubConfig.Init(Config.WaterEffectConfig);
		SwimIdleEffect = Config.SwimIdleEffectRef;
		SwimNormalEffect = Config.SwimNormalEffectRef;
		SwimFastEffect = Config.SwimFastEffectRef;
		VehicleEffect = new SceneCharacterVehicleEffect();
		VehicleEffect.Start(owner);
		VehicleEffect.Enable();
		int num = Config.MaterialEffectConfig.Num();
		for (int i = 0; i < num; i++)
		{
			UPhysicalMaterial key = Config.MaterialEffectConfig.GetKey(i);
			SWaterEffectSubConfig sWaterEffectSubConfig = Config.MaterialEffectConfig.Get(key);
			if ((UnrealScriptStructProxy)(object)sWaterEffectSubConfig != (UnrealScriptStructProxy)null)
			{
				WaterEffectSubConfig waterEffectSubConfig = new WaterEffectSubConfig();
				waterEffectSubConfig.Init(sWaterEffectSubConfig);
				OnMaterialSubConfig[key] = waterEffectSubConfig;
			}
		}
		int size = 12;
		VelocityHistory.Initialize(size);
		IsReady = true;
		Log.Instance.Info((ELogModule)77, (ELogAuthor)26, "WaterEffect Start", new ReadOnlySpan<(string, object)>(("Owner", (object)owner)));
	}

	public void Enable()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected Obj, but got Unknown
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Expected Obj, but got Unknown
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		if (IsReady)
		{
			CharacterActorComponent? characterActorComponent = Owner.CharacterActorComponent;
			object ownerStateComponent;
			if (characterActorComponent == null)
			{
				ownerStateComponent = null;
			}
			else
			{
				Entity entity = ((EntityComponent)characterActorComponent).Entity;
				ownerStateComponent = ((entity != null) ? entity.GetComponent<CharacterUnifiedStateComponent>() : null);
			}
			OwnerStateComponent = (CharacterUnifiedStateComponent?)ownerStateComponent;
			UActorComponent componentByClass = ((AActor)Owner).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroCharWetControllerComponent.StaticClass()));
			WetController = (UKuroCharWetControllerComponent?)(object)((componentByClass is UKuroCharWetControllerComponent) ? componentByClass : null);
			WetStateTagId = GameplayTagUtils.GetTagIdByName("TA.表现.角色.状态效果.湿身");
			LastWetStateTagActive = false;
			BlackRainTagId = GameplayTagUtils.GetTagIdByName("TA.表现.角色.状态效果.下黑雨");
			LastBlackRainActive = false;
			CharWetMPC = ResourceSystem.Instance.Load<UMaterialParameterCollection>("/Game/Aki/Render/Data/MPC_GlobalShaderParameters.MPC_GlobalShaderParameters", "js_undefined");
			BlackRainParamName = new FName("CharWetRenderBlackRainInt");
			IsEnabled = true;
			ShoreTraceElement = new UTraceSphereElement();
			((UTraceBaseElement)ShoreTraceElement).bIsSingle = true;
			((UTraceBaseElement)ShoreTraceElement).bTraceComplex = false;
			((UTraceBaseElement)ShoreTraceElement).bIgnoreSelf = true;
			((UTraceBaseElement)ShoreTraceElement).WorldContextObject = (UObject)(object)Owner;
			ShoreTraceElement.Radius = 50f;
			((UTraceBaseElement)ShoreTraceElement).SetTraceTypeQuery(KuroTraceTypeQuery.Water);
			if (UKismetSystemLibrary.GetConsoleVariableFloatValue("r.Kuro.InteractionEffect.IESystemDebugDraw") > 0f)
			{
				((UTraceBaseElement)ShoreTraceElement).SetDrawDebugTrace((EDrawDebugTrace)1);
				TraceElementCommon.Instance.SetTraceColor((UTraceBaseElement)(object)ShoreTraceElement, new FLinearColor(255f, 255f, 0f, 1f));
				TraceElementCommon.Instance.SetTraceHitColor((UTraceBaseElement)(object)ShoreTraceElement, new FLinearColor(0f, 255f, 0f, 1f));
			}
			ShoreTraceDelegate = new FAsyncTraceDelegate();
			ShoreTraceDelegate.Bind((Action<bool, UTraceBaseElement, double, double>)SetShoreTraceState);
			CharacterActorComponent? characterActorComponent2 = Owner.CharacterActorComponent;
			Entity val = ((characterActorComponent2 != null) ? ((EntityComponent)characterActorComponent2).Entity : null);
			if (val != null)
			{
				EventSystem.Instance.AddWithTarget<bool>(val, EEventName.OnCharFootOnTheGround, OnOwnerCharFootOnTheGround);
			}
			Log.Instance.Info((ELogModule)77, (ELogAuthor)26, "WaterEffect Enabled", new ReadOnlySpan<(string, object)>(("Owner", (object)Owner)));
		}
	}

	public void Disable()
	{
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		if (!IsEnabled)
		{
			return;
		}
		TsBaseCharacter? owner = Owner;
		object obj;
		if (owner == null)
		{
			obj = null;
		}
		else
		{
			CharacterActorComponent? characterActorComponent = owner.CharacterActorComponent;
			obj = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
		}
		Entity val = (Entity)obj;
		if (val != null)
		{
			EventSystem.Instance.RemoveWithTarget<bool>(val, EEventName.OnCharFootOnTheGround, OnOwnerCharFootOnTheGround);
		}
		if (EffectSystem.Instance.IsValid(Handle))
		{
			EffectSystem.Instance.StopEffectById(Handle, "[SceneCharacterWaterEffect.Disable]", immediately: true);
			Handle = 0;
		}
		if (EffectSystem.Instance.IsValid(AudioEffectHandle))
		{
			EffectSystem.Instance.StopEffectById(AudioEffectHandle, "[SceneCharacterWaterEffect.Disable]", immediately: true);
			AudioEffectHandle = 0;
		}
		if (VehicleEffect != null)
		{
			VehicleEffect.Disable();
		}
		if (LastWetStateTagActive)
		{
			TsBaseCharacter? owner2 = Owner;
			object obj2;
			if (owner2 == null)
			{
				obj2 = null;
			}
			else
			{
				CharacterActorComponent? characterActorComponent2 = owner2.CharacterActorComponent;
				if (characterActorComponent2 == null)
				{
					obj2 = null;
				}
				else
				{
					Entity entity = ((EntityComponent)characterActorComponent2).Entity;
					obj2 = ((entity != null) ? entity.GetComponent<BaseTagComponent>() : null);
				}
			}
			((BaseTagComponent)obj2)?.RemoveTag((int?)WetStateTagId);
			LastWetStateTagActive = false;
		}
		if (LastBlackRainActive)
		{
			if (CharWetMPC != null && BlackRainParamName != FName.NAME_None)
			{
				UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)GlobalData.World, CharWetMPC, BlackRainParamName, 0f);
			}
			LastBlackRainActive = false;
		}
		WetController = null;
		CharWetMPC = null;
		BlackRainParamName = FName.NAME_None;
		IsEnabled = false;
		UTraceSphereElement? shoreTraceElement = ShoreTraceElement;
		if (shoreTraceElement != null)
		{
			((UTraceBaseElement)shoreTraceElement).Dispose();
		}
		ShoreTraceElement = null;
		ShoreTraceDelegate = null;
		Log.Instance.Info((ELogModule)77, (ELogAuthor)26, "WaterEffect Disabled", new ReadOnlySpan<(string, object)>(("Owner", (object)Owner)));
	}

	public void Tick()
	{
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		if (!IsEnabled)
		{
			return;
		}
		UpdateWetStateTag();
		UpdateBlackRainMaterial();
		if (VehicleEffect != null)
		{
			VehicleEffect.Tick();
		}
		CharacterActorComponent? characterActorComponent = Owner.CharacterActorComponent;
		object obj;
		if (characterActorComponent == null)
		{
			obj = null;
		}
		else
		{
			Entity entity = ((EntityComponent)characterActorComponent).Entity;
			obj = ((entity != null) ? entity.GetComponent<CharacterMoveComponent>() : null);
		}
		CharacterMoveComponent characterMoveComponent = (CharacterMoveComponent)obj;
		if (characterMoveComponent != null)
		{
			Vector val = Vector.Create(CurrentWaterNormal.X, CurrentWaterNormal.Y, 0.0 - CurrentWaterNormal.Z);
			if (characterMoveComponent.GravityDirect.DotProduct(val) < 0.20000000298023224)
			{
				return;
			}
		}
		CharacterActorComponent? characterActorComponent2 = Owner.CharacterActorComponent;
		object obj2;
		if (characterActorComponent2 == null)
		{
			obj2 = null;
		}
		else
		{
			Entity entity2 = ((EntityComponent)characterActorComponent2).Entity;
			obj2 = ((entity2 != null) ? entity2.GetComponent<CharacterBuffComponent>() : null);
		}
		if (((BaseBuffComponent)obj2)?.GetBuffById(640003011L) != null)
		{
			return;
		}
		CharacterActorComponent? characterActorComponent3 = Owner.CharacterActorComponent;
		object obj3;
		if (characterActorComponent3 == null)
		{
			obj3 = null;
		}
		else
		{
			Entity entity3 = ((EntityComponent)characterActorComponent3).Entity;
			obj3 = ((entity3 != null) ? entity3.GetComponent<BaseTagComponent>() : null);
		}
		if (obj3 != null && ((BaseTagComponent)obj3).HasTag(GameplayTagDefine.EGameplayTagId["GameplayEffect.ShieldWaterMoveEffect"]))
		{
			return;
		}
		if (EffectSystem.Instance.IsValid(Handle) && !IsBlackWave && !FindNoWaterPhysicalMaterial)
		{
			EffectSystem.Instance.HandleSeekToTime(Handle, (float)CurrentSpeed, autoLoop: false);
			OneOf<KuroEffectActorHandle, AActor> effectActor = EffectSystem.Instance.GetEffectActor(Handle);
			Vector currentWaterLocation = CurrentWaterLocation;
			currentWaterLocation.X = ((AActor)Owner).D_K2_GetActorLocation().X;
			currentWaterLocation.Y = ((AActor)Owner).D_K2_GetActorLocation().Y;
			effectActor.D_K2_SetActorLocation(currentWaterLocation.ToUeVector(false), bSweep: false, ref PhysicsUtils.Instance.DefaultHitResult, bTeleport: true);
			FVectorDouble val2 = CurrentWaterNormal.ToUeVector(false);
			FVectorDouble val3 = ((AActor)Owner).D_GetActorForwardVector();
			FVectorDouble val4 = UKismetMathLibrary.D_Cross_VectorVector(val2, val3);
			val3 = UKismetMathLibrary.D_Cross_VectorVector(val4, val2);
			effectActor.K2_SetActorRotation(UKismetMathLibrary.D_MakeRotationFromAxes(val3, val4, val2), bTeleportPhysics: true);
			if (EffectSystem.Instance.IsValid(AudioEffectHandle))
			{
				EffectSystem.Instance.GetEffectActor(AudioEffectHandle).D_K2_SetActorLocation(CurrentWaterLocation.ToUeVector(false), bSweep: false, ref PhysicsUtils.Instance.DefaultHitResult, bTeleport: true);
			}
		}
		if (OwnerHeight > 0f)
		{
			float num = MathUtils.Instance.Clamp((float)(CurrentWaterDepth / (double)OwnerHeight), 0f, 1f);
			AudioSystem.Instance.SetRtpcValue("amb_water_depth", num, (Nullable)new SetRtpcValueArgs
			{
				Actor = (AActor)(object)Owner
			});
		}
	}

	protected void UpdateWetStateTag()
	{
		if (WetController == null || !((UnrealObject)WetController).IsValid() || WetStateTagId == 0)
		{
			return;
		}
		bool bWetStateTagActive = WetController.bWetStateTagActive;
		if (bWetStateTagActive == LastWetStateTagActive)
		{
			return;
		}
		LastWetStateTagActive = bWetStateTagActive;
		TsBaseCharacter? owner = Owner;
		object obj;
		if (owner == null)
		{
			obj = null;
		}
		else
		{
			CharacterActorComponent? characterActorComponent = owner.CharacterActorComponent;
			if (characterActorComponent == null)
			{
				obj = null;
			}
			else
			{
				Entity entity = ((EntityComponent)characterActorComponent).Entity;
				obj = ((entity != null) ? entity.GetComponent<BaseTagComponent>() : null);
			}
		}
		BaseTagComponent baseTagComponent = (BaseTagComponent)obj;
		if (baseTagComponent != null)
		{
			if (bWetStateTagActive)
			{
				baseTagComponent.AddTag(WetStateTagId);
			}
			else
			{
				baseTagComponent.RemoveTag(WetStateTagId);
			}
		}
	}

	protected void UpdateBlackRainMaterial()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (CharWetMPC == null || BlackRainParamName == FName.NAME_None || BlackRainTagId == 0)
		{
			return;
		}
		TsBaseCharacter? owner = Owner;
		object obj;
		if (owner == null)
		{
			obj = null;
		}
		else
		{
			CharacterActorComponent? characterActorComponent = owner.CharacterActorComponent;
			if (characterActorComponent == null)
			{
				obj = null;
			}
			else
			{
				Entity entity = ((EntityComponent)characterActorComponent).Entity;
				obj = ((entity != null) ? entity.GetComponent<BaseTagComponent>() : null);
			}
		}
		bool flag = ((BaseTagComponent)obj)?.HasTag(BlackRainTagId) ?? false;
		if (flag != LastBlackRainActive)
		{
			LastBlackRainActive = flag;
			UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)GlobalData.World, CharWetMPC, BlackRainParamName, flag ? 1f : 0f);
		}
	}

	public bool IsMaterialInUse(UPhysicalMaterial physicalMaterial)
	{
		if (OnMaterialSubConfig.TryGetValue(physicalMaterial, out WaterEffectSubConfig value))
		{
			if (value.TriggerInGrass)
			{
				return RenderDataManager.Instance.GetPlayerInGrass();
			}
			return true;
		}
		return false;
	}

	public void SetStateNone(Vector velocity)
	{
		if (!IsEnabled)
		{
			return;
		}
		VelocityHistory.AddVelocity(velocity);
		CurrentSpeed = velocity.Size();
		CurrentVelocity.Set(velocity.X, velocity.Y, velocity.Z);
		if (State != EWaterEffectState.None)
		{
			if (CurrentSubConfig != null)
			{
				OnCharacterJumpOutWater(velocity, CurrentWaterLocation, CurrentWaterNormal, CurrentSubConfig, CurrentWaterDepth);
			}
			StopEffect();
			CurrentSubConfig = null;
			State = EWaterEffectState.None;
		}
		if (VehicleEffect != null)
		{
			VehicleEffect.IsVehicleWaterState = false;
		}
	}

	public void SetStateInWater(double waterDepth, Vector waterNormal, Vector velocity, Vector location, double waterHeight)
	{
		if (!IsEnabled)
		{
			return;
		}
		CharacterActorComponent? characterActorComponent = Owner.CharacterActorComponent;
		object obj;
		if (characterActorComponent == null)
		{
			obj = null;
		}
		else
		{
			Entity entity = ((EntityComponent)characterActorComponent).Entity;
			obj = ((entity != null) ? entity.GetComponent<CharacterDriveVehicleComponent>() : null);
		}
		CharacterDriveVehicleComponent characterDriveVehicleComponent = (CharacterDriveVehicleComponent)obj;
		if (characterDriveVehicleComponent != null && characterDriveVehicleComponent.IsOnVehicle)
		{
			SetStateNone(velocity);
			return;
		}
		CurrentWaterDepth = waterDepth;
		CurrentWaterLocation.Set(location.X, location.Y, waterHeight);
		CurrentWaterNormal = waterNormal;
		VelocityHistory.AddVelocity(velocity);
		CurrentSpeed = velocity.Size();
		CurrentVelocity.Set(velocity.X, velocity.Y, velocity.Z);
		if (State == EWaterEffectState.None)
		{
			OnCharacterFallInWater(velocity, CurrentWaterLocation, waterNormal, InWaterSubConfig, waterDepth);
		}
		ECharMoveState? eCharMoveState = OwnerStateComponent?.MoveState;
		if (eCharMoveState == ECharMoveState.NormalSwim)
		{
			SpawnEffect(SwimNormalEffect, null, location, physicsMaterialWater: false);
		}
		else if (eCharMoveState == ECharMoveState.FastSwim)
		{
			SpawnEffect(SwimFastEffect, null, location, physicsMaterialWater: false);
		}
		else
		{
			WadeMoveSearchSpeed = CurrentSpeed;
			bool flag = ShouldUseShallowFootSplashes(InWaterSubConfig, waterDepth);
			WaterEffectItem waterEffectItem = InWaterSubConfig.FindWadeMoveEffect(waterDepth, WadeMoveSearchSpeed, flag);
			if (waterEffectItem != null)
			{
				SpawnEffect(waterEffectItem.EffectDataPath, waterEffectItem.AudioEffectDataPath, location, physicsMaterialWater: false);
			}
			else if (flag)
			{
				StopEffect();
			}
			else if (waterDepth > (double)InWaterSubConfig.FallJumpDepthThreshold && eCharMoveState == ECharMoveState.Other)
			{
				SpawnEffect(SwimIdleEffect, null, location, physicsMaterialWater: false);
			}
			else
			{
				StopEffect();
			}
		}
		CurrentSubConfig = InWaterSubConfig;
		State = EWaterEffectState.InWater;
	}

	public void SetStateInWaterEnviData(FKuroEnviInteractionData? enviData, Vector velocity, Vector location)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		if (!IsEnabled || (UnrealScriptStructProxy)(object)enviData == (UnrealScriptStructProxy)null)
		{
			return;
		}
		EIData = enviData;
		CharacterActorComponent? characterActorComponent = Owner.CharacterActorComponent;
		object obj;
		if (characterActorComponent == null)
		{
			obj = null;
		}
		else
		{
			Entity entity = ((EntityComponent)characterActorComponent).Entity;
			obj = ((entity != null) ? entity.GetComponent<CharacterDriveVehicleComponent>() : null);
		}
		CharacterDriveVehicleComponent characterDriveVehicleComponent = (CharacterDriveVehicleComponent)obj;
		if (characterDriveVehicleComponent != null && characterDriveVehicleComponent.IsOnVehicle && !IsMotorState)
		{
			SetStateNone(velocity);
			return;
		}
		CurrentWaterDepth = enviData.WaterDepth;
		CurrentWaterLocation.Set(location.X, location.Y, (double)enviData.HitWaterLocation.Z);
		CurrentWaterNormal.Set((double)enviData.HitWaterNormal.X, (double)enviData.HitWaterNormal.Y, (double)enviData.HitWaterNormal.Z);
		VelocityHistory.AddVelocity(velocity);
		CurrentSpeed = velocity.Size();
		CurrentVelocity.Set(velocity.X, velocity.Y, velocity.Z);
		if (State == EWaterEffectState.None)
		{
			OnCharacterFallInWater(velocity, CurrentWaterLocation, CurrentWaterNormal, InWaterSubConfig, CurrentWaterDepth);
		}
		if (IsMotorState)
		{
			if (VehicleEffect != null)
			{
				VehicleEffect.IsVehicleWaterState = true;
				VehicleEffect.SetStateInWaterEnviData(enviData);
			}
			StopEffect();
		}
		else
		{
			ECharMoveState? eCharMoveState = OwnerStateComponent?.MoveState;
			if (eCharMoveState == ECharMoveState.NormalSwim)
			{
				SpawnEffect(SwimNormalEffect, null, location, physicsMaterialWater: false);
			}
			else if (eCharMoveState == ECharMoveState.FastSwim)
			{
				SpawnEffect(SwimFastEffect, null, location, physicsMaterialWater: false);
			}
			else
			{
				Vector currentWaterNormal = CurrentWaterNormal;
				currentWaterNormal.GetSafeNormal(currentWaterNormal, 9.99999993922529E-09);
				double num = velocity.DotProduct(currentWaterNormal);
				double speed = (WadeMoveSearchSpeed = Math.Sqrt(CurrentSpeed * CurrentSpeed - num * num));
				bool flag = ShouldUseShallowFootSplashes(InWaterSubConfig, CurrentWaterDepth);
				WaterEffectItem waterEffectItem = InWaterSubConfig.FindWadeMoveEffect(CurrentWaterDepth, speed, flag);
				if (waterEffectItem != null)
				{
					SpawnEffect(waterEffectItem.EffectDataPath, waterEffectItem.AudioEffectDataPath, location, physicsMaterialWater: false);
				}
				else if (flag)
				{
					StopEffect();
				}
				else if (CurrentWaterDepth > (double)InWaterSubConfig.FallJumpDepthThreshold && eCharMoveState == ECharMoveState.Other)
				{
					SpawnEffect(SwimIdleEffect, null, location, physicsMaterialWater: false);
				}
				else
				{
					StopEffect();
				}
			}
			if (VehicleEffect != null)
			{
				VehicleEffect.IsVehicleWaterState = false;
			}
			CurrentSubConfig = InWaterSubConfig;
		}
		State = EWaterEffectState.InWater;
	}

	private bool ClampMaterialInteractionByDistance(double footToMaterialDistance)
	{
		if (footToMaterialDistance <= 100.0)
		{
			return false;
		}
		if (State != EWaterEffectState.None || Handle != 0 || AudioEffectHandle != 0)
		{
			StopEffect();
		}
		CurrentSubConfig = null;
		State = EWaterEffectState.None;
		if (VehicleEffect != null)
		{
			VehicleEffect.IsVehicleWaterState = false;
		}
		return true;
	}

	public void SetStateOnMaterialEnviData(UPhysicalMaterial material, Vector velocity, Vector location, FKuroEnviInteractionData? enviData)
	{
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		if (!IsEnabled)
		{
			return;
		}
		EIData = enviData;
		TsBaseCharacter? owner = Owner;
		UCapsuleComponent val = ((owner != null) ? ((ACharacter)owner).CapsuleComponent : null);
		double footToMaterialDistance = (((UnrealScriptStructProxy)(object)enviData != (UnrealScriptStructProxy)null && val != null) ? ((double)(enviData.CapsuleToBlock - val.GetScaledCapsuleHalfHeight())) : double.PositiveInfinity);
		if (ClampMaterialInteractionByDistance(footToMaterialDistance))
		{
			return;
		}
		WaterEffectSubConfig valueOrDefault = OnMaterialSubConfig.GetValueOrDefault(material);
		if (valueOrDefault == null)
		{
			SetStateNone(velocity);
			return;
		}
		if (VehicleEffect != null)
		{
			VehicleEffect.IsVehicleWaterState = false;
		}
		if (OwnerStateComponent?.MoveState != ECharMoveState.Soar)
		{
			CurrentWaterDepth = enviData.WaterDepth;
			CurrentWaterLocation.Set(location.X, location.Y, (double)enviData.HitWaterLocationWithOffset.Z);
			CurrentWaterNormal.Set((double)enviData.HitWaterNormal.X, (double)enviData.HitWaterNormal.Y, (double)enviData.HitWaterNormal.Z);
			VelocityHistory.AddVelocity(velocity);
			CurrentSpeed = velocity.Size();
			CurrentVelocity.Set(velocity.X, velocity.Y, velocity.Z);
			if (State == EWaterEffectState.None)
			{
				OnCharacterFallInWater(velocity, CurrentWaterLocation, CurrentWaterNormal, valueOrDefault, CurrentWaterDepth);
			}
			Vector currentWaterNormal = CurrentWaterNormal;
			currentWaterNormal.GetSafeNormal(currentWaterNormal, 9.99999993922529E-09);
			double num = velocity.DotProduct(currentWaterNormal);
			double speed = (WadeMoveSearchSpeed = Math.Sqrt(CurrentSpeed * CurrentSpeed - num * num));
			bool flag = ShouldUseShallowFootSplashes(valueOrDefault, CurrentWaterDepth);
			WaterEffectItem waterEffectItem = valueOrDefault.FindWadeMoveEffect(CurrentWaterDepth, speed, flag);
			if (waterEffectItem != null)
			{
				SpawnEffect(waterEffectItem.EffectDataPath, waterEffectItem.AudioEffectDataPath, location, physicsMaterialWater: true);
			}
			else if (flag)
			{
				StopEffect();
			}
			CurrentSubConfig = valueOrDefault;
			State = EWaterEffectState.OnMaterial;
		}
	}

	public void SetWaterDataEnviDataCheckFly(FKuroEnviInteractionData? enviData, Vector location, Vector velocity)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		if (!IsEnabled || (UnrealScriptStructProxy)(object)enviData == (UnrealScriptStructProxy)null || Owner == null)
		{
			return;
		}
		CurrentWaterDepth = enviData.WaterDepth;
		CurrentWaterNormal.Set((double)enviData.HitWaterNormal.X, (double)enviData.HitWaterNormal.Y, (double)enviData.HitWaterNormal.Z);
		CurrentToWaterHeight = enviData.CapsuleToWater;
		CurrentWaterLocation.Set(location.X, location.Y, (double)enviData.HitWaterLocation.Z);
		IsTraceWater = enviData.bTraceWater;
		IsBlackWave = enviData.bTouchBlackWave;
		VelocityHistory.AddVelocity(velocity);
		CurrentSpeed = velocity.Size();
		CurrentVelocity.Set(velocity.X, velocity.Y, velocity.Z);
		if (((ACharacter)Owner).CharacterMovement != null && !IsBlackWave)
		{
			ECharMoveState? eCharMoveState = OwnerStateComponent?.MoveState;
			IsMotorState = false;
			CharacterActorComponent? characterActorComponent = Owner.CharacterActorComponent;
			object obj;
			if (characterActorComponent == null)
			{
				obj = null;
			}
			else
			{
				Entity entity = ((EntityComponent)characterActorComponent).Entity;
				obj = ((entity != null) ? entity.GetComponent<BaseTagComponent>() : null);
			}
			BaseTagComponent baseTagComponent = (BaseTagComponent)obj;
			if (baseTagComponent != null && baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.驾驶期间"]))
			{
				IsMotorState = true;
			}
			bool num = eCharMoveState == ECharMoveState.Soar && !enviData.bInWater;
			bool flag = IsMotorState && CurrentSpeed > 100.0 && !(baseTagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.状态.空中状态"]) ?? false);
			bool flag2 = baseTagComponent != null && baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.悬浮.冲刺移动"]) && (baseTagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["角色.AimisiMd10011.状态.主控机甲"]) ?? false);
			bool flag3 = baseTagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.状态.空中状态.翱翔"]) ?? false;
			if ((num | flag | flag2 | flag3) && IsTraceWater)
			{
				int? currentValue = GameSettingsManager.Instance.GetCurrentValue(EFunction.IMAGEQUALITY);
				if (!currentValue.HasValue || currentValue < 2 || Info.Instance.IsMobilePlatform())
				{
					return;
				}
				EFlyWaterEffectState flyWaterType = EFlyWaterEffectState.Default;
				if (flag3)
				{
					flyWaterType = EFlyWaterEffectState.MotorSoaring;
				}
				OnCharacterFlyOnWater(velocity, InWaterSubConfig, flyWaterType);
			}
		}
		FindNoWaterPhysicalMaterial = enviData.HitPhysicMaterialArray.Contains("DynamicWater");
		if (VehicleEffect != null)
		{
			VehicleEffect.UpdateVehicleEffectData(enviData, IsMotorState, VelocityHistory.GetMaxVelocity(), IsBlackWave);
		}
	}

	public void SetStateOnMaterial(UPhysicalMaterial material, double waterDepth, Vector waterNormal, Vector velocity, Vector location, double waterHeight)
	{
		if (!IsEnabled || ClampMaterialInteractionByDistance(0.0 - waterDepth))
		{
			return;
		}
		WaterEffectSubConfig valueOrDefault = OnMaterialSubConfig.GetValueOrDefault(material);
		if (valueOrDefault == null)
		{
			SetStateNone(velocity);
			return;
		}
		CurrentWaterDepth = waterDepth;
		CurrentWaterLocation.Set(location.X, location.Y, waterHeight);
		CurrentWaterNormal = waterNormal;
		VelocityHistory.AddVelocity(velocity);
		CurrentSpeed = velocity.Size();
		CurrentVelocity.Set(velocity.X, velocity.Y, velocity.Z);
		if (State == EWaterEffectState.None)
		{
			OnCharacterFallInWater(velocity, CurrentWaterLocation, waterNormal, valueOrDefault, waterDepth);
		}
		WadeMoveSearchSpeed = CurrentSpeed;
		bool flag = ShouldUseShallowFootSplashes(valueOrDefault, waterDepth);
		WaterEffectItem waterEffectItem = valueOrDefault.FindWadeMoveEffect(waterDepth, WadeMoveSearchSpeed, flag);
		if (waterEffectItem != null)
		{
			SpawnEffect(waterEffectItem.EffectDataPath, waterEffectItem.AudioEffectDataPath, location, physicsMaterialWater: true);
		}
		else if (flag)
		{
			StopEffect();
		}
		CurrentSubConfig = valueOrDefault;
		State = EWaterEffectState.OnMaterial;
	}

	protected void OnCharacterFallInWater(Vector speed, Vector location, Vector normal, WaterEffectSubConfig subConfig, double waterDepth)
	{
		if (IsEnabled && !(waterDepth < (double)subConfig.FallJumpDepthThreshold))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Owner", Owner);
			buffer[1] = ("vel", VelocityHistory.GetMaxVelocityDirection(Vector.Create(0.0 - CurrentWaterNormal.X, 0.0 - CurrentWaterNormal.Y, 0.0 - CurrentWaterNormal.Z)));
			instance.Info((ELogModule)77, (ELogAuthor)26, "WaterEffect Spawn Fall In Water", (ReadOnlySpan<(string, object)>)buffer);
			WaterEffectItem waterEffectItem = subConfig.FindFallEffectAtSpeed((float)VelocityHistory.GetMaxVelocityDirection(Vector.Create(0.0 - CurrentWaterNormal.X, 0.0 - CurrentWaterNormal.Y, 0.0 - CurrentWaterNormal.Z)));
			if (waterEffectItem != null)
			{
				Vector location2 = Vector.Create(location.X + speed.X * (double)Config.FallJumpPositionFix, location.Y + speed.Y * (double)Config.FallJumpPositionFix, location.Z);
				SpawnFallEffect(waterEffectItem.EffectDataPath, waterEffectItem.AudioEffectDataPath, location2, normal);
			}
		}
	}

	protected void OnCharacterJumpOutWater(Vector speed, Vector location, Vector normal, WaterEffectSubConfig subConfig, double waterDepth)
	{
		if (IsEnabled && !(waterDepth < (double)subConfig.FallJumpDepthThreshold))
		{
			Log.Instance.Info((ELogModule)77, (ELogAuthor)26, "WaterEffect Spawn Jump Out of Water", new ReadOnlySpan<(string, object)>(("Owner", (object)Owner)));
			WaterEffectItem waterEffectItem = subConfig.FindJumpEffectAtSpeed((float)VelocityHistory.GetMaxVelocityDirection(CurrentWaterNormal));
			if (waterEffectItem != null)
			{
				Vector location2 = Vector.Create(location.X + speed.X * (double)Config.FallJumpPositionFix, location.Y + speed.Y * (double)Config.FallJumpPositionFix, location.Z);
				SpawnFallEffect(waterEffectItem.EffectDataPath, waterEffectItem.AudioEffectDataPath, location2, normal);
			}
		}
	}

	protected void StopEffect()
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected Obj, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected Obj, but got Unknown
		int effectHandle = Handle;
		if (effectHandle != 0 && EffectSystem.Instance.IsValid(effectHandle))
		{
			EffectSystem.Instance.HandleSeekToTime(effectHandle, -1f, autoLoop: false);
			float num = Config.TimeExistAfterDead * 1000f;
			if (num > 20f)
			{
				TimerSystem.Instance.Delay((TTimerAction)((float deltaTime) =>
				{
					if (EffectSystem.Instance.IsValid(effectHandle))
					{
						EffectSystem.Instance.StopEffectById(effectHandle, "[SceneCharacterWaterEffect.StopEffect]", immediately: true);
					}
				}), (float)(int)num, (Stat)null, (string)null, true, 1f);
			}
			else
			{
				TimerSystem.Instance.Next((TTimerAction)((float deltaTime) =>
				{
					if (EffectSystem.Instance.IsValid(effectHandle))
					{
						EffectSystem.Instance.StopEffectById(effectHandle, "[SceneCharacterWaterEffect.StopEffect]", immediately: true);
					}
				}), (Stat)null, (string)null);
			}
		}
		Handle = 0;
		if (EffectSystem.Instance.IsValid(AudioEffectHandle))
		{
			EffectSystem.Instance.StopEffectById(AudioEffectHandle, "[SceneCharacterWaterEffect.StopEffect]", immediately: true);
		}
		AudioEffectHandle = 0;
	}

	protected void SpawnEffect(TSoftObjectPtr<UEffectModelBase>? effectDataPath, TSoftObjectPtr<UEffectModelBase>? audioEffectDataPath, Vector location, bool physicsMaterialWater)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		if (EffectSystem.Instance.IsValid(Handle) && !(HandlePath != effectDataPath))
		{
			return;
		}
		StopEffect();
		if (effectDataPath == (TSoftObjectPtr<UEffectModelBase>)null || IsBlackWave || (UnrealScriptStructProxy)(object)EIData == (UnrealScriptStructProxy)null || FindNoWaterPhysicalMaterial || (!physicsMaterialWater && EIData.CapsuleToBlock < EIData.CapsuleToWater))
		{
			return;
		}
		ref FTransformDouble emptyUeTransform = ref EmptyUeTransform;
		FVectorDouble val = location.ToUeVector(false);
		emptyUeTransform.SetLocation(ref val);
		Handle = EffectSystem.Instance.SpawnEffect((UObject?)(object)Owner, new Nullable(EmptyUeTransform), ((FSoftObjectPtr)effectDataPath).ToAssetPathName(), "[SceneCharacterWaterEffect.SpawnEffect]", new EffectContext(null, (UObject?)(object)Owner), EEffectType.Fight);
		EffectSystem.Instance.FreezeHandle(Handle, freeze: true);
		if (EffectSystem.Instance.IsValid(Handle))
		{
			HandlePath = effectDataPath;
		}
		if (audioEffectDataPath != (TSoftObjectPtr<UEffectModelBase>)null)
		{
			string text = ((FSoftObjectPtr)audioEffectDataPath).ToAssetPathName();
			if (!string.IsNullOrEmpty(text))
			{
				AudioEffectHandle = EffectSystem.Instance.SpawnEffect((UObject?)(object)Owner, new Nullable(EmptyUeTransform), text, "[SceneCharacterWaterEffect.SpawnEffect(Audio)]", new EffectContext(null, (UObject?)(object)Owner), EEffectType.Fight);
			}
		}
	}

	protected int SpawnFallEffect(TSoftObjectPtr<UEffectModelBase>? effectDataPath, TSoftObjectPtr<UEffectModelBase>? audioEffectDataPath, Vector location, Vector normal)
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		if (effectDataPath == (TSoftObjectPtr<UEffectModelBase>)null || IsBlackWave || FindNoWaterPhysicalMaterial)
		{
			return -1;
		}
		TsBaseCharacter? owner = Owner;
		object obj;
		if (owner == null)
		{
			obj = null;
		}
		else
		{
			CharacterActorComponent? characterActorComponent = owner.CharacterActorComponent;
			if (characterActorComponent == null)
			{
				obj = null;
			}
			else
			{
				Entity entity = ((EntityComponent)characterActorComponent).Entity;
				obj = ((entity != null) ? entity.GetComponent<CharacterMoveComponent>() : null);
			}
		}
		CharacterMoveComponent characterMoveComponent = (CharacterMoveComponent)obj;
		if (characterMoveComponent != null)
		{
			Vector val = Vector.Create(CurrentWaterNormal.X, CurrentWaterNormal.Y, 0.0 - CurrentWaterNormal.Z);
			if (characterMoveComponent.GravityDirect.DotProduct(val) < 0.20000000298023224)
			{
				return -1;
			}
			if (Math.Abs(characterMoveComponent.GravityDirect.Z) < 0.8999999761581421)
			{
				return -1;
			}
		}
		if (IsMotorState && VehicleEffect != null)
		{
			VehicleEffect.OnFallInWater(location, normal);
			return -1;
		}
		ref FTransformDouble emptyUeTransform = ref EmptyUeTransform;
		FVectorDouble val2 = location.ToUeVector(false);
		emptyUeTransform.SetLocation(ref val2);
		ref FTransformDouble emptyUeTransform2 = ref EmptyUeTransform;
		val2 = normal.ToUeVector(false);
		FRotator val3 = UKismetMathLibrary.D_MakeRotFromZ(ref val2);
		FQuat val4 = val3.Quaternion();
		emptyUeTransform2.SetRotation(ref val4);
		string path = ((FSoftObjectPtr)effectDataPath).ToAssetPathName();
		int result = EffectSystem.Instance.SpawnUnloopedEffect((UObject?)(object)GlobalData.World, new Nullable(EmptyUeTransform), path, "[SceneCharacterWaterEffect.SpawnFallEffect]", new EffectContext(null, (UObject?)(object)Owner));
		if (audioEffectDataPath != (TSoftObjectPtr<UEffectModelBase>)null)
		{
			string text = ((FSoftObjectPtr)audioEffectDataPath).ToAssetPathName();
			if (!string.IsNullOrEmpty(text))
			{
				EffectSystem.Instance.SpawnUnloopedEffect((UObject?)(object)GlobalData.World, new Nullable(EmptyUeTransform), text, "[SceneCharacterWaterEffect.SpawnFallEffect(Audio)]", null, EEffectType.Fight);
			}
		}
		return result;
	}

	protected void OnCharacterFlyOnWater(Vector speed, WaterEffectSubConfig subConfig, EFlyWaterEffectState flyWaterType)
	{
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Expected Obj, but got Unknown
		//IL_0442: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0412: Unknown result type (might be due to invalid IL or missing references)
		//IL_0414: Unknown result type (might be due to invalid IL or missing references)
		//IL_046b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Expected Obj, but got Unknown
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_050c: Unknown result type (might be due to invalid IL or missing references)
		if (!IsEnabled || FindNoWaterPhysicalMaterial || CurrentToWaterHeight > subConfig.FlyEffectHeightThreshold)
		{
			return;
		}
		WaterEffectItem waterEffectItem = subConfig.FindFlyEffectAtSpeed((float)VelocityHistory.GetMaxVelocity());
		if (waterEffectItem == null)
		{
			return;
		}
		TsBaseCharacter? owner = Owner;
		object obj;
		if (owner == null)
		{
			obj = null;
		}
		else
		{
			CharacterActorComponent? characterActorComponent = owner.CharacterActorComponent;
			if (characterActorComponent == null)
			{
				obj = null;
			}
			else
			{
				Entity entity = ((EntityComponent)characterActorComponent).Entity;
				obj = ((entity != null) ? entity.GetComponent<CharacterMoveComponent>() : null);
			}
		}
		CharacterMoveComponent characterMoveComponent = (CharacterMoveComponent)obj;
		if (characterMoveComponent != null)
		{
			Vector val = Vector.Create(CurrentWaterNormal.X, CurrentWaterNormal.Y, 0.0 - CurrentWaterNormal.Z);
			if (characterMoveComponent.GravityDirect.DotProduct(val) < 0.20000000298023224)
			{
				return;
			}
		}
		Vector val2 = Vector.Create(CurrentWaterLocation.X + speed.X * 0.30000001192092896, CurrentWaterLocation.Y + speed.Y * 0.30000001192092896, CurrentWaterLocation.Z);
		if (RippleSwim == null && Owner != null)
		{
			RippleSwim = UKuroRenderingRuntimeBPPluginBPLibrary.GetActorOfClass((UObject)(object)Owner, TSubclassOf<AActor>.op_Implicit(BP_RippleSwim_C.StaticClass())) as BP_RippleSwim_C;
		}
		if (RippleSwim != null && flyWaterType != EFlyWaterEffectState.MotorSoaring)
		{
			FVector2D currentRippleCenter = RippleSwim.CurrentRippleCenter;
			FVector2D safeNormal = currentRippleCenter.GetSafeNormal(1E-08f);
			val2.X = CurrentWaterLocation.X + (double)currentRippleCenter.X + (double)(IsMotorState ? 0f : (safeNormal.X * RippleSwim.PlayerSize * 1.1f));
			val2.Y = CurrentWaterLocation.Y + (double)currentRippleCenter.Y + (double)(IsMotorState ? 0f : (safeNormal.Y * RippleSwim.PlayerSize * 1.1f));
		}
		else if (flyWaterType == EFlyWaterEffectState.MotorSoaring)
		{
			val2.X = CurrentWaterLocation.X + speed.X * 0.15000000596046448;
			val2.Y = CurrentWaterLocation.Y + speed.Y * 0.15000000596046448;
		}
		ShoreTraceTicker++;
		if (ShoreTraceTicker >= 3 && characterMoveComponent != null)
		{
			ShoreTraceTicker = 0;
			Vector val3 = val2;
			val3.AdditionEqual(speed.MultiplyEqual(0.10000000149011612));
			ShoreTraceHandle = DetectShoreForFlyEffect(val3);
		}
		Rotator val4 = Rotator.Create();
		if (characterMoveComponent != null)
		{
			Vector val5 = Vector.Create(0.0 - characterMoveComponent.GravityDirect.X, 0.0 - characterMoveComponent.GravityDirect.Y, 0.0 - characterMoveComponent.GravityDirect.Z);
			MathUtils.Instance.LookRotationUpFirst(speed, val5, (object)val4);
		}
		val4.Yaw += 90f;
		ref FTransformDouble emptyUeTransform = ref EmptyUeTransform;
		FVectorDouble val6 = val2.ToUeVector(false);
		emptyUeTransform.SetLocation(ref val6);
		ref FTransformDouble emptyUeTransform2 = ref EmptyUeTransform;
		FRotator val7 = val4.ToUeRotator();
		FQuat val8 = val7.Quaternion();
		emptyUeTransform2.SetRotation(ref val8);
		string text = "";
		switch (flyWaterType)
		{
		case EFlyWaterEffectState.Default:
			if (waterEffectItem.EffectDataPath != (TSoftObjectPtr<UEffectModelBase>)null)
			{
				text = ((FSoftObjectPtr)waterEffectItem.EffectDataPath).ToAssetPathName();
			}
			break;
		case EFlyWaterEffectState.MotorSoaring:
			text = "/Game/Aki/Effect/EffectGroup/Common/Water/DA_Fx_Group_SI3_FlyWater_Gliding.DA_Fx_Group_SI3_FlyWater_Gliding";
			break;
		}
		if (!EffectSystem.Instance.IsValid(FlyWaterHandle) || text != FlyWaterEffectPath)
		{
			if (EffectSystem.Instance.IsValid(FlyWaterHandle))
			{
				int oldFlyHandle = FlyWaterHandle;
				TimerSystem.Instance.Delay((TTimerAction)((float deltaTime) =>
				{
					if (EffectSystem.Instance.IsValid(oldFlyHandle))
					{
						EffectSystem.Instance.StopEffectById(oldFlyHandle, "[SceneCharacterWaterEffect.StopEffect]", immediately: true);
					}
				}), 1000f, (Stat)null, (string)null, true, 1f);
			}
			if (!string.IsNullOrEmpty(text))
			{
				FlyWaterHandle = EffectSystem.Instance.SpawnEffect((UObject?)(object)Owner, new Nullable(EmptyUeTransform), text, "[SceneCharacterWaterEffect.SpawnEffect(FlyWaterEffect)]", new EffectContext(null, (UObject?)(object)Owner));
				OneOf<KuroEffectActorHandle, AActor> effectActor = EffectSystem.Instance.GetEffectActor(FlyWaterHandle);
				Log.Instance.Info((ELogModule)77, (ELogAuthor)84, "WaterEffect Spawn Fly on Water", new ReadOnlySpan<(string, object)>(("WaterEffectActor", (object)effectActor.D_K2_GetActorLocation())));
				FlyWaterEffectPath = text;
			}
		}
		OneOf<KuroEffectActorHandle, AActor> effectActor2 = EffectSystem.Instance.GetEffectActor(FlyWaterHandle);
		if (effectActor2.HasValue && IsTraceWater && !IsTracedShore)
		{
			FHitResult sweepHitResult = new FHitResult();
			effectActor2.D_K2_SetActorTransform(in EmptyUeTransform, bSweep: false, ref sweepHitResult, bTeleport: false);
			EffectParameterNiagara effectParameterNiagara = new EffectParameterNiagara();
			effectParameterNiagara.UserParameterFloat = new List<(FName, float)>();
			effectParameterNiagara.UserParameterFloat.Add((FNameUtil.GetDynamicFName("DistanceToWater").Value, CurrentToWaterHeight));
			double num = 1.0;
			if (subConfig.FallJumpDepthThreshold > 0f)
			{
				num = Math.Min(0.8, CurrentWaterDepth / (double)subConfig.FallJumpDepthThreshold);
			}
			effectParameterNiagara.UserParameterFloat.Add((FNameUtil.GetDynamicFName("SpriteScale").Value, (float)num));
			EffectSystem.Instance.SetEffectParameterNiagara(FlyWaterHandle, effectParameterNiagara);
		}
	}

	private void OnOwnerCharFootOnTheGround(bool isLeftFoot)
	{
		if (!IsEnabled || Owner == null || IsMotorState)
		{
			return;
		}
		CharacterActorComponent? characterActorComponent = Owner.CharacterActorComponent;
		object obj;
		if (characterActorComponent == null)
		{
			obj = null;
		}
		else
		{
			Entity entity = ((EntityComponent)characterActorComponent).Entity;
			obj = ((entity != null) ? entity.GetComponent<CharacterMoveComponent>() : null);
		}
		CharacterMoveComponent characterMoveComponent = (CharacterMoveComponent)obj;
		if (characterMoveComponent != null)
		{
			Vector val = Vector.Create(CurrentWaterNormal.X, CurrentWaterNormal.Y, 0.0 - CurrentWaterNormal.Z);
			if (characterMoveComponent.GravityDirect.DotProduct(val) < 0.20000000298023224)
			{
				return;
			}
		}
		CharacterActorComponent? characterActorComponent2 = Owner.CharacterActorComponent;
		object obj2;
		if (characterActorComponent2 == null)
		{
			obj2 = null;
		}
		else
		{
			Entity entity2 = ((EntityComponent)characterActorComponent2).Entity;
			obj2 = ((entity2 != null) ? entity2.GetComponent<CharacterBuffComponent>() : null);
		}
		if (((BaseBuffComponent)obj2)?.GetBuffById(640003011L) != null)
		{
			return;
		}
		CharacterActorComponent? characterActorComponent3 = Owner.CharacterActorComponent;
		object obj3;
		if (characterActorComponent3 == null)
		{
			obj3 = null;
		}
		else
		{
			Entity entity3 = ((EntityComponent)characterActorComponent3).Entity;
			obj3 = ((entity3 != null) ? entity3.GetComponent<BaseTagComponent>() : null);
		}
		if ((obj3 != null && ((BaseTagComponent)obj3).HasTag(GameplayTagDefine.EGameplayTagId["GameplayEffect.ShieldWaterMoveEffect"])) || (State != EWaterEffectState.InWater && State != EWaterEffectState.OnMaterial))
		{
			return;
		}
		WaterEffectSubConfig currentSubConfig = CurrentSubConfig;
		if (currentSubConfig == null || !ShouldUseShallowFootSplashes(currentSubConfig, CurrentWaterDepth))
		{
			return;
		}
		ECharMoveState? eCharMoveState = OwnerStateComponent?.MoveState;
		if (eCharMoveState != ECharMoveState.NormalSwim && eCharMoveState != ECharMoveState.FastSwim)
		{
			WaterEffectItem waterEffectItem = currentSubConfig.FindShallowMoveEffect(CurrentWaterDepth, WadeMoveSearchSpeed);
			if (waterEffectItem != null)
			{
				TrySpawnShallowMoveFootSplash(waterEffectItem, isLeftFoot);
			}
		}
	}

	private void TrySpawnShallowMoveFootSplash(WaterEffectItem item, bool isLeftFoot)
	{
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		if (item.EffectDataPath == (TSoftObjectPtr<UEffectModelBase>)null || IsBlackWave || (UnrealScriptStructProxy)(object)EIData == (UnrealScriptStructProxy)null || FindNoWaterPhysicalMaterial)
		{
			return;
		}
		TsBaseCharacter owner = Owner;
		if (owner == null)
		{
			return;
		}
		USkeletalMeshComponent mesh = ((ACharacter)owner).Mesh;
		if (mesh == null)
		{
			return;
		}
		CharacterActorComponent? characterActorComponent = owner.CharacterActorComponent;
		object obj;
		if (characterActorComponent == null)
		{
			obj = null;
		}
		else
		{
			Entity entity = ((EntityComponent)characterActorComponent).Entity;
			obj = ((entity != null) ? entity.GetComponent<CharacterMoveComponent>() : null);
		}
		CharacterMoveComponent characterMoveComponent = (CharacterMoveComponent)obj;
		if (characterMoveComponent != null)
		{
			Vector val = Vector.Create(CurrentWaterNormal.X, CurrentWaterNormal.Y, 0.0 - CurrentWaterNormal.Z);
			if (characterMoveComponent.GravityDirect.DotProduct(val) < 0.20000000298023224 || Math.Abs(characterMoveComponent.GravityDirect.Z) < 0.8999999761581421)
			{
				return;
			}
		}
		if (IsMotorState && VehicleEffect != null)
		{
			return;
		}
		FName val2 = (isLeftFoot ? CharacterFootEffectComponent.LeftFootSocketName : CharacterFootEffectComponent.RightFootSocketName);
		FVectorDouble val3 = ((USceneComponent)mesh).D_GetSocketLocation(val2);
		double num = CurrentWaterNormal.SizeSquared();
		double num2 = CurrentVelocity.X;
		double num3 = CurrentVelocity.Y;
		if (num > 9.99999993922529E-09)
		{
			double num4 = CurrentVelocity.DotProduct(CurrentWaterNormal) / num;
			num2 -= CurrentWaterNormal.X * num4;
			num3 -= CurrentWaterNormal.Y * num4;
		}
		double num5 = Math.Sqrt(num2 * num2 + num3 * num3);
		double num6 = ((num5 > 9.99999993922529E-09) ? Math.Min(0.05, 50.0 / num5) : 0.0);
		Vector val4 = Vector.Create(val3.X + num2 * num6, val3.Y + num3 * num6, CurrentWaterLocation.Z);
		ref FTransformDouble emptyUeTransform = ref EmptyUeTransform;
		FVectorDouble val5 = val4.ToUeVector(false);
		emptyUeTransform.SetLocation(ref val5);
		ref FTransformDouble emptyUeTransform2 = ref EmptyUeTransform;
		val5 = CurrentWaterNormal.ToUeVector(false);
		FRotator val6 = UKismetMathLibrary.D_MakeRotFromZ(ref val5);
		FQuat val7 = val6.Quaternion();
		emptyUeTransform2.SetRotation(ref val7);
		string path = ((FSoftObjectPtr)item.EffectDataPath).ToAssetPathName();
		EffectSystem.Instance.SpawnUnloopedEffect((UObject?)(object)GlobalData.World, new Nullable(EmptyUeTransform), path, "[SceneCharacterWaterEffect.TrySpawnShallowMoveFootSplash]", new EffectContext(null, (UObject?)(object)owner));
		if (item.AudioEffectDataPath != (TSoftObjectPtr<UEffectModelBase>)null)
		{
			string text = ((FSoftObjectPtr)item.AudioEffectDataPath).ToAssetPathName();
			if (!string.IsNullOrEmpty(text))
			{
				EffectSystem.Instance.SpawnUnloopedEffect((UObject?)(object)GlobalData.World, new Nullable(EmptyUeTransform), text, "[SceneCharacterWaterEffect.TrySpawnShallowMoveFootSplash(Audio)]", null, EEffectType.Fight);
			}
		}
	}

	private bool ShouldUseShallowFootSplashes(WaterEffectSubConfig subConfig, double depth)
	{
		if (Info.Instance.IsMobilePlatform() || !subConfig.ShouldUseShallowFootSplashes(depth))
		{
			return false;
		}
		FGameplayTagContainer shallowFallbackTag = subConfig.ShallowFallbackTag;
		if ((UnrealScriptStructProxy)(object)shallowFallbackTag == (UnrealScriptStructProxy)null || shallowFallbackTag.GameplayTags.Num() == 0)
		{
			return true;
		}
		TsBaseCharacter? owner = Owner;
		object obj;
		if (owner == null)
		{
			obj = null;
		}
		else
		{
			CharacterActorComponent? characterActorComponent = owner.CharacterActorComponent;
			if (characterActorComponent == null)
			{
				obj = null;
			}
			else
			{
				Entity entity = ((EntityComponent)characterActorComponent).Entity;
				obj = ((entity != null) ? entity.GetComponent<BaseTagComponent>() : null);
			}
		}
		return !(((BaseTagComponent)obj)?.HasAnyTagContainer(shallowFallbackTag) ?? false);
	}

	private TraceHandle DetectShoreForFlyEffect(Vector shoreTraceLocation)
	{
		TsBaseCharacter? owner = Owner;
		object obj;
		if (owner == null)
		{
			obj = null;
		}
		else
		{
			CharacterActorComponent? characterActorComponent = owner.CharacterActorComponent;
			if (characterActorComponent == null)
			{
				obj = null;
			}
			else
			{
				Entity entity = ((EntityComponent)characterActorComponent).Entity;
				obj = ((entity != null) ? entity.GetComponent<CharacterMoveComponent>() : null);
			}
		}
		CharacterMoveComponent characterMoveComponent = (CharacterMoveComponent)obj;
		Vector val = Vector.Create(-500.0 * characterMoveComponent.GravityDirect.X + shoreTraceLocation.X, -500.0 * characterMoveComponent.GravityDirect.Y + shoreTraceLocation.Y, -500.0 * characterMoveComponent.GravityDirect.Z + shoreTraceLocation.Z);
		Vector val2 = Vector.Create(3000.0 * characterMoveComponent.GravityDirect.X + shoreTraceLocation.X, 3000.0 * characterMoveComponent.GravityDirect.Y + shoreTraceLocation.Y, 3000.0 * characterMoveComponent.GravityDirect.Z + shoreTraceLocation.Z);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)ShoreTraceElement, (IVector)(object)val);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)ShoreTraceElement, (IVector)(object)val2);
		return TraceElementCommon.Instance.AsyncSphereTrace(ShoreTraceElement, "WaterEffect_ShoreTrace", ShoreTraceDelegate);
	}

	private void SetShoreTraceState(bool hitResult, UTraceBaseElement? element, double frame, double index)
	{
		if ((ShoreTraceHandle != null && (double)ShoreTraceHandle.Frame > frame) || (ShoreTraceHandle != null && MathUtils.Instance.IsNearlyEqual((double)ShoreTraceHandle.Frame, frame, (double?)null) && (double)ShoreTraceHandle.Index > index))
		{
			return;
		}
		if (hitResult)
		{
			if (IsTracedShore)
			{
				Log.Instance.Info((ELogModule)77, (ELogAuthor)84, "LLX  TraceChange True to False", default(ReadOnlySpan<(string, object)>));
			}
			IsTracedShore = false;
		}
		else
		{
			if (!IsTracedShore)
			{
				Log.Instance.Info((ELogModule)77, (ELogAuthor)84, "LLX  TraceChange False to True", default(ReadOnlySpan<(string, object)>));
			}
			IsTracedShore = true;
		}
	}

	public SceneCharacterWaterEffect()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
	}
}
