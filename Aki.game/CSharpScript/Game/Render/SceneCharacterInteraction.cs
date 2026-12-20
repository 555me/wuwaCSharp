using System;
using AkiClient.Game.Aki.Render.RuntimeBP.Interaction;
using CSharpScript.Core.Common;
using CSharpScript.Game.Utils;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class SceneCharacterInteraction : IStaticVariableResetter
{
	public TsBaseCharacter? OwnerCharacter;

	public UKuroEnviInteractionComponent? EnviInteractionComponent;

	public Nullable ActorLocation;

	public Vector? TsActorLocation;

	public Vector? TsPreviousActorLocation;

	public Vector? ActorSpeed;

	protected PDA_InteractionPlayerConfig_C? Config;

	protected SceneCharacterWaterEffect? WaterEffect;

	private readonly SceneCharacterWaterScreenEffect WaterScreenEffect = new SceneCharacterWaterScreenEffect();

	private readonly SceneCharacterWaterBubbleEffect WaterBubbleEffect = new SceneCharacterWaterBubbleEffect();

	protected SceneCharacterTriggerEffect? TriggerEffect;

	protected SceneCharacterFoliageEffect? FoliageEffect;

	protected double CapsuleHalfHeight;

	protected bool IsEnable;

	protected bool IsInWaterOrOnMaterial;

	protected bool IsInAudioShr;

	protected Nullable AudioShrTag;

	protected UPhysicalMaterial? PhysicalMaterial;

	protected double WaterHeight;

	protected Vector? WaterNormal;

	protected float UpdateWaterStateInternal = 0.3f;

	protected float UpdateWaterStateInternalPc = 0.15f;

	protected float UpdateWaterStateInternalScale = 1f;

	protected float UpdateWaterStateCounter;

	protected bool UseCppCheck;

	protected FKuroEnviInteractionData? EnviInteractionData;

	private static readonly FName NoCollisionProfileName;

	private const string PROFILE_KEY = "SceneCharacterInteraction_CheckInWater";

	private const string AUDIO_TAG_PREFIX = "Audio_";

	private static UTraceSphereElement? SphereTrace;

	private const bool DebugWaterTrace = false;

	protected Vector? TempVector { get; private set; }

	static SceneCharacterInteraction()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		NoCollisionProfileName = new FName("NoCollision");
		SphereTrace = null;
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public void SetInWater()
	{
		IsInWaterOrOnMaterial = true;
		PhysicalMaterial = null;
	}

	public void SetOnMaterial(UPhysicalMaterial physicalMaterial)
	{
		IsInWaterOrOnMaterial = true;
		PhysicalMaterial = physicalMaterial;
	}

	public bool GetInWater()
	{
		if (IsInWaterOrOnMaterial)
		{
			return PhysicalMaterial == null;
		}
		return false;
	}

	public bool GetInAudioShr()
	{
		return IsInAudioShr;
	}

	public FName GetAudioShrTag()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return AudioShrTag.Value;
	}

	public double GetWaterHitLocationZ()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnrealScriptStructProxy)(object)EnviInteractionData != (UnrealScriptStructProxy)null))
		{
			return double.NegativeInfinity;
		}
		return EnviInteractionData.HitWaterLocation.Z;
	}

	public double GetWaterHeight()
	{
		return WaterHeight;
	}

	public double GetWaterDepth()
	{
		if (UseCppCheck)
		{
			return ((UnrealScriptStructProxy)(object)EnviInteractionData != (UnrealScriptStructProxy)null) ? EnviInteractionData.WaterDepth : 0f;
		}
		return WaterHeight - (TsActorLocation.Z - CapsuleHalfHeight);
	}

	public void Start(TsBaseCharacter owner, PDA_InteractionPlayerConfig_C config, float updateInternalScale = 1f)
	{
		OwnerCharacter = owner;
		UpdateWaterStateInternalScale = updateInternalScale;
		if (config != null)
		{
			Config = config;
			Init();
			Enable();
		}
		else
		{
			Log.Instance.Error((ELogModule)24, (ELogAuthor)26, ": 创建了没有配置的交互控制", new ReadOnlySpan<(string, object)>(("Actor", (object)OwnerCharacter)));
		}
	}

	private FName FindAudioShrubTagFromComp(UStaticMesh staticMesh)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < staticMesh.Tags.Num(); i++)
		{
			string text = ((object)staticMesh.Tags.Get(i)/*cast due to constrained. prefix*/).ToString();
			if (text.StartsWith("Audio_", StringComparison.Ordinal))
			{
				return new FName(text.Substring("Audio_".Length));
			}
		}
		return FNameUtil.NONE;
	}

	public void Update(float deltaSeconds)
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		WaterScreenEffect.Update(IsEnable ? OwnerCharacter : null);
		WaterBubbleEffect.Update(IsEnable ? OwnerCharacter : null, deltaSeconds);
		if (!IsEnable)
		{
			WaterEffect?.ResetFlyWaterPostProcess();
			WaterEffect?.ResetWaterSplashAudio();
			return;
		}
		UseCppCheck = UKismetSystemLibrary.GetConsoleVariableFloatValue("r.Kuro.InteractionEffect.UseCppWaterEffect") > 0f;
		if (UseCppCheck)
		{
			UKuroEnviInteractionComponent? enviInteractionComponent = EnviInteractionComponent;
			EnviInteractionData = ((enviInteractionComponent != null) ? enviInteractionComponent.GetEnviInteractionData() : null);
		}
		else
		{
			WaterEffect?.InvalidateFlyWaterPostProcessInput();
		}
		if (OwnerCharacter != null && ((UnrealObject)OwnerCharacter).IsValid())
		{
			ActorLocation = ((AActor)OwnerCharacter).D_K2_GetActorLocation();
			Vector? tsPreviousActorLocation = TsPreviousActorLocation;
			if (tsPreviousActorLocation != null)
			{
				tsPreviousActorLocation.DeepCopy(TsActorLocation);
			}
			Vector? tsActorLocation = TsActorLocation;
			if (tsActorLocation != null)
			{
				FVectorDouble value = ActorLocation.Value;
				tsActorLocation.FromUeVector(ref value);
			}
			Vector? tsActorLocation2 = TsActorLocation;
			if (tsActorLocation2 != null)
			{
				tsActorLocation2.Subtraction(TsPreviousActorLocation, TempVector);
			}
			Vector? tempVector = TempVector;
			if (tempVector != null)
			{
				tempVector.Division((double)deltaSeconds, ActorSpeed);
			}
			bool flag = true;
			UpdateWaterStateCounter -= deltaSeconds;
			if (UpdateWaterStateCounter > 0f)
			{
				flag = false;
			}
			else
			{
				UpdateWaterStateCounter = UpdateWaterStateInternal;
			}
			if (UseCppCheck)
			{
				flag = true;
			}
			if (WaterEffect != null)
			{
				if (flag)
				{
					CheckInWater(deltaSeconds);
					double num = TsActorLocation.Z - CapsuleHalfHeight;
					if (UseCppCheck)
					{
						WaterEffect.SetWaterDataEnviDataCheckFly(EnviInteractionData, TsActorLocation, ActorSpeed);
					}
					if (IsInWaterOrOnMaterial)
					{
						if (PhysicalMaterial == null)
						{
							if (UseCppCheck)
							{
								WaterEffect.SetStateInWaterEnviData(EnviInteractionData, ActorSpeed, TsActorLocation);
							}
							else
							{
								WaterEffect.SetStateInWater(WaterHeight - num, WaterNormal, ActorSpeed, TsActorLocation, WaterHeight);
							}
						}
						else if (UseCppCheck)
						{
							WaterEffect.SetStateOnMaterialEnviData(PhysicalMaterial, ActorSpeed, TsActorLocation, EnviInteractionData);
						}
						else
						{
							WaterEffect.SetStateOnMaterial(PhysicalMaterial, WaterHeight - num, WaterNormal, ActorSpeed, TsActorLocation, WaterHeight);
						}
					}
					else
					{
						WaterEffect.SetStateNone(ActorSpeed);
					}
				}
				WaterEffect.Tick(deltaSeconds);
			}
			if (TriggerEffect != null && (UnrealScriptStructProxy)(object)EnviInteractionData != (UnrealScriptStructProxy)null)
			{
				TriggerEffect.Data = EnviInteractionData;
				TriggerEffect.Tick();
			}
			if (FoliageEffect != null)
			{
				FoliageEffect.Tick(deltaSeconds);
			}
			IsInAudioShr = false;
			AudioShrTag = FNameUtil.NONE;
			if ((UnrealScriptStructProxy)(object)EnviInteractionData != (UnrealScriptStructProxy)null && EnviInteractionData.bHitAudioShrub && EnviInteractionData.AudioShrubStaticMeshComp != null)
			{
				FName collisionProfileName = ((UPrimitiveComponent)EnviInteractionData.AudioShrubStaticMeshComp).GetCollisionProfileName();
				if (collisionProfileName.Equals(NoCollisionProfileName))
				{
					IsInAudioShr = true;
					UStaticMesh staticMesh = EnviInteractionData.AudioShrubStaticMeshComp.StaticMesh;
					AudioShrTag = ((staticMesh != null) ? FindAudioShrubTagFromComp(staticMesh) : FNameUtil.NONE);
				}
			}
		}
		else
		{
			WaterEffect?.ResetFlyWaterPostProcess();
			WaterEffect?.ResetWaterSplashAudio();
		}
	}

	public void Init()
	{
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		TsBaseCharacter? ownerCharacter = OwnerCharacter;
		if (((ownerCharacter != null) ? ((ACharacter)ownerCharacter).CapsuleComponent : null) != null)
		{
			CapsuleHalfHeight = ((ACharacter)OwnerCharacter).CapsuleComponent.CapsuleHalfHeight;
			WaterEffect = new SceneCharacterWaterEffect();
			WaterEffect.Config = Config.水特效;
			WaterEffect.Start(OwnerCharacter);
			WaterEffect.Enable();
			if (!Info.Instance.IsMobilePlatform())
			{
				TriggerEffect = new SceneCharacterTriggerEffect();
				TriggerEffect.Start(OwnerCharacter);
				TriggerEffect.Enable();
				FoliageEffect = new SceneCharacterFoliageEffect();
				FoliageEffect.Start(OwnerCharacter);
				FoliageEffect.Enable();
			}
		}
		IsEnable = false;
		TempVector = Vector.Create();
		ActorSpeed = Vector.Create();
		if (OwnerCharacter != null)
		{
			ActorLocation = ((AActor)OwnerCharacter).D_K2_GetActorLocation();
			TsActorLocation = Vector.Create((IVector)(object)ActorLocation.Value);
			TsPreviousActorLocation = Vector.Create((IVector)(object)ActorLocation.Value);
		}
		if (1 != 0)
		{
			UpdateWaterStateInternal = UpdateWaterStateInternalPc;
		}
		UpdateWaterStateInternal *= UpdateWaterStateInternalScale;
	}

	public void Enable()
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)79, (ELogAuthor)26, "交互配置启用", new ReadOnlySpan<(string, object)>(("Actor", (object)OwnerCharacter)));
		InitTraceInfo();
		IsEnable = true;
		WaterScreenEffect.Reset();
		WaterScreenEffect.Update(OwnerCharacter);
		WaterBubbleEffect.Reset();
		WaterBubbleEffect.Update(OwnerCharacter, 0f);
		TsBaseCharacter? ownerCharacter = OwnerCharacter;
		UActorComponent obj = ((ownerCharacter != null) ? ((AActor)ownerCharacter).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroEnviInteractionComponent.StaticClass())) : null);
		EnviInteractionComponent = (UKuroEnviInteractionComponent?)(object)((obj is UKuroEnviInteractionComponent) ? obj : null);
		if (EnviInteractionComponent != null)
		{
			EnviInteractionComponent.bUpdateWaterEID = true;
			EnviInteractionComponent.bUpdateRainOcclusion = true;
		}
		TsBaseCharacter? ownerCharacter2 = OwnerCharacter;
		if (((ownerCharacter2 != null) ? ((ACharacter)ownerCharacter2).CapsuleComponent : null) != null)
		{
			CheckInWater(0f);
		}
	}

	public void Disable()
	{
		Log.Instance.Info((ELogModule)79, (ELogAuthor)26, "交互配置禁用", new ReadOnlySpan<(string, object)>(("Actor", (object)OwnerCharacter)));
		IsEnable = false;
		WaterScreenEffect.Reset();
		WaterBubbleEffect.Reset();
		ClearInWaterOrOnMaterialState();
		WaterEffect?.Disable();
		TriggerEffect?.Disable();
		FoliageEffect?.Disable();
		if (EnviInteractionComponent != null)
		{
			EnviInteractionComponent.bUpdateWaterEID = false;
			EnviInteractionComponent.bUpdateRainOcclusion = false;
		}
	}

	public bool GetEnabled()
	{
		return IsEnable;
	}

	public void Destroy()
	{
		Disable();
	}

	public void ClearInWaterOrOnMaterialState()
	{
		IsInWaterOrOnMaterial = false;
		PhysicalMaterial = null;
	}

	private static void InitTraceInfo()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		UTraceSphereElement val = new UTraceSphereElement();
		((UTraceBaseElement)val).WorldContextObject = (UObject)(object)GlobalData.World;
		((UTraceBaseElement)val).bIsSingle = false;
		((UTraceBaseElement)val).bIgnoreSelf = true;
		val.Radius = 1f;
		TArray<TEnumAsByte<EObjectTypeQuery>> val2 = new TArray<TEnumAsByte<EObjectTypeQuery>>();
		val2.Add(TEnumAsByte<EObjectTypeQuery>.op_Implicit(KuroObjectTypeQuery.WorldStatic));
		val2.Add(TEnumAsByte<EObjectTypeQuery>.op_Implicit(KuroObjectTypeQuery.KuroWater));
		((UTraceBaseElement)val).SetObjectTypesQuery(ref val2);
		((UTraceBaseElement)val).DrawTime = 10f;
		TraceElementCommon.Instance.SetTraceColor((UTraceBaseElement)(object)val, ColorUtils.LinearGreen);
		TraceElementCommon.Instance.SetTraceHitColor((UTraceBaseElement)(object)val, ColorUtils.LinearRed);
		((UTraceBaseElement)val).SetDrawDebugTrace((EDrawDebugTrace)0);
		SphereTrace = val;
	}

	public static void SetTraceDebug(bool enable)
	{
		if (SphereTrace != null)
		{
			((UTraceBaseElement)SphereTrace).SetDrawDebugTrace((EDrawDebugTrace)(enable ? 2 : 0));
		}
	}

	protected void CheckInWater(float delta)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
		if (UseCppCheck)
		{
			if ((UnrealScriptStructProxy)(object)EnviInteractionData != (UnrealScriptStructProxy)null)
			{
				FVectorDouble val = ((USceneComponent)((ACharacter)OwnerCharacter).CapsuleComponent).D_K2_GetComponentLocation();
				WaterHeight = Vector.Distance(Vector.Create((IVector)(object)EnviInteractionData.HitWaterLocation), Vector.Create((IVector)(object)val));
				WaterNormal = Vector.Create((IVector)(object)EnviInteractionData.HitWaterNormal);
				if (EnviInteractionData.bInWater)
				{
					SetInWater();
					return;
				}
				if (EnviInteractionData.HitPhysicMaterial == null)
				{
					UPhysicalMaterial globalFootstepMaterial = RenderDataManager.Instance.GetGlobalFootstepMaterial();
					EnviInteractionData.HitPhysicMaterial = globalFootstepMaterial;
				}
				if (EnviInteractionData.HitPhysicMaterial != null)
				{
					SceneCharacterWaterEffect? waterEffect = WaterEffect;
					if (waterEffect != null && waterEffect.IsMaterialInUse(EnviInteractionData.HitPhysicMaterial))
					{
						SetOnMaterial(EnviInteractionData.HitPhysicMaterial);
						return;
					}
				}
			}
			ClearInWaterOrOnMaterialState();
			return;
		}
		PDA_InteractionPlayerConfig_C? config = Config;
		if (config == null || !config.启用水面交互)
		{
			return;
		}
		if (SphereTrace == null)
		{
			InitTraceInfo();
		}
		UCapsuleComponent capsuleComponent = ((ACharacter)OwnerCharacter).CapsuleComponent;
		FVectorDouble val2 = ((USceneComponent)capsuleComponent).D_K2_GetComponentLocation();
		FVectorDouble val3 = new FVectorDouble(0.0, 0.0, (double)capsuleComponent.CapsuleHalfHeight);
		FVectorDouble val4 = new FVectorDouble(0.0, 0.0, (double)(0f - capsuleComponent.CapsuleHalfHeight - Config.射线向下延长));
		Vector val5 = Vector.Create(val2.X + val3.X, val2.Y + val3.Y, val2.Z + val3.Z);
		Vector val6 = Vector.Create(val2.X + val4.X, val2.Y + val4.Y, val2.Z + val4.Z);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)SphereTrace, (IVector)(object)val5);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)SphereTrace, (IVector)(object)val6);
		bool flag = TraceElementCommon.Instance.SphereTrace(SphereTrace, "SceneCharacterInteraction_CheckInWater");
		UTraceSphereElement? sphereTrace = SphereTrace;
		UKuroHitResult val7 = ((sphereTrace != null) ? ((UTraceBaseElement)sphereTrace).HitResult : null);
		if (flag && val7 != null && val7.bBlockingHit)
		{
			int hitCount = val7.GetHitCount();
			UPhysicalMaterial globalFootstepMaterial2 = RenderDataManager.Instance.GetGlobalFootstepMaterial();
			for (int i = 0; i < hitCount; i++)
			{
				UPrimitiveComponent val8 = val7.Components.Get(i).Get();
				Nullable val9 = ((val8 != null) ? new Nullable(val8.BodyInstance.CollisionResponses.ResponseToChannels.GameTraceChannel2) : ((Nullable)null));
				if ((val9.HasValue ? new int?(TEnumAsByte<ECollisionResponse>.op_Implicit(val9.GetValueOrDefault())) : ((int?)null)) == 2)
				{
					WaterHeight = val7.LocationZ_Array.Get(i);
					WaterNormal = Vector.Create((double)val7.ImpactNormalX_Array.Get(i), (double)val7.ImpactNormalY_Array.Get(i), (double)val7.ImpactNormalZ_Array.Get(i));
					SetInWater();
					return;
				}
				UPrimitiveComponent val10 = val7.Components.Get(i).Get();
				if (val10 is ULandscapeHeightfieldCollisionComponent)
				{
					PhysicalMaterial = TWeakObjectPtr<UPhysicalMaterial>.op_Implicit(val7.PhysMaterials.Get(i));
					if (PhysicalMaterial == null || !WaterEffect.IsMaterialInUse(PhysicalMaterial))
					{
						PhysicalMaterial = globalFootstepMaterial2;
					}
				}
				else
				{
					val9 = ((val10 != null) ? new Nullable(val10.BodyInstance.CollisionResponses.ResponseToChannels.WorldStatic) : ((Nullable)null));
					if ((val9.HasValue ? new int?(TEnumAsByte<ECollisionResponse>.op_Implicit(val9.GetValueOrDefault())) : ((int?)null)) == 2)
					{
						PhysicalMaterial = UKuroRenderingRuntimeBPPluginBPLibrary.GetComponentPhysicalMaterial(val10);
						if (PhysicalMaterial == null || !WaterEffect.IsMaterialInUse(PhysicalMaterial))
						{
							PhysicalMaterial = globalFootstepMaterial2;
						}
					}
				}
				if (PhysicalMaterial != null && WaterEffect.IsMaterialInUse(PhysicalMaterial))
				{
					WaterHeight = val7.LocationZ_Array.Get(i);
					WaterNormal = Vector.Create((double)val7.ImpactNormalX_Array.Get(i), (double)val7.ImpactNormalY_Array.Get(i), (double)val7.ImpactNormalZ_Array.Get(i));
					SetOnMaterial(PhysicalMaterial);
					return;
				}
				val9 = ((val10 != null) ? new Nullable(val10.BodyInstance.CollisionResponses.ResponseToChannels.WorldStatic) : ((Nullable)null));
				if ((val9.HasValue ? new int?(TEnumAsByte<ECollisionResponse>.op_Implicit(val9.GetValueOrDefault())) : ((int?)null)) == 2)
				{
					break;
				}
			}
		}
		ClearInWaterOrOnMaterialState();
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		SphereTrace = null;
	}
}
