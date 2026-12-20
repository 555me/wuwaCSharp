using System;
using System.Collections.Generic;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Utils;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class SceneCharacterTriggerEffect
{
	private const float DELAY_OUT_BUSH_EFFECT = 1000f;

	private const double MECH_SPRINT_TREE_SIZE_SCALE = 1.2;

	private const double MECH_SPRINT_TREE_COUNT_SCALE = 1.2;

	private const double MECH_SPRINT_TREE_SPEED_SCALE = 1.2;

	private const string BUSH_WALK_EFFCT = "/Game/Aki/Effect/DataAsset/Niagara/Common/Interaction/DA_Fx_HideOnBush_Loop.DA_Fx_HideOnBush_Loop";

	private const string BUSH_OUT_EFFCT = "/Game/Aki/Effect/DataAsset/Niagara/Common/Interaction/DA_Fx_HideOnBush_Out.DA_Fx_HideOnBush_Out";

	private const string BUSH_IN_EFFCT = "/Game/Aki/Effect/DataAsset/Niagara/Common/Interaction/DA_Fx_HideOnBush_RushIn.DA_Fx_HideOnBush_RushIn";

	private const string BUSH_OUT_EFFCT_INDEX1 = "/Game/Aki/Effect/DataAsset/Niagara/Common/Interaction/DA_Fx_HideOnBush_Out_Index1.DA_Fx_HideOnBush_Out_Index1";

	private const string BUSH_IN_EFFCT_INDEX1 = "/Game/Aki/Effect/DataAsset/Niagara/Common/Interaction/DA_Fx_HideOnBush_RushIn_Index1.DA_Fx_HideOnBush_RushIn_Index1";

	private const string SOARING_TREE_EFFCT = "/Game/Aki/Effect/DataAsset/Niagara/Common/Interaction/DA_Fx_SoaringTreeOut.DA_Fx_SoaringTreeOut";

	private const string SOARING_TREE_EFFCT_SPECIAL = "/Game/Aki/Effect/DataAsset/Niagara/Common/Interaction/DA_Fx_SoaringTreeOutSpecialFoliage.DA_Fx_SoaringTreeOutSpecialFoliage";

	private const string CVAR_ENABLE_BUSH_INTERACTION_EFFECT = "r.Kuro.InteractionEffect.EnableBushInteractionEffect";

	public TsBaseCharacter? Owner;

	public CharacterUnifiedStateComponent? OwnerStateComponent;

	public PlayerGameplayCueComponent? CueComponent;

	public FKuroEnviInteractionData? Data;

	public FKuroEnviInteractionData? CacheData;

	public bool IsReady;

	protected int BushEffectHandle;

	protected FVectorDouble CurrentVelocity = new FVectorDouble();

	protected FTransformDouble EmptyUeTransform = new FTransformDouble();

	protected VelocityHistoryCache VelocityHistory = new VelocityHistoryCache();

	public bool IsEnabled;

	public void Start(TsBaseCharacter owner)
	{
		if (((UnrealObject)owner).IsValid())
		{
			Owner = owner;
			IsReady = true;
			VelocityHistory.Initialize(12);
			Log.Instance.Info((ELogModule)79, (ELogAuthor)84, "TriggerEffect Start", new ReadOnlySpan<(string, object)>(("Owner", (object)owner)));
		}
	}

	public void Enable()
	{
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
			IsEnabled = true;
			Log.Instance.Info((ELogModule)79, (ELogAuthor)84, "TriggerEffect Enabled", new ReadOnlySpan<(string, object)>(("Owner", (object)Owner)));
		}
	}

	public void Disable()
	{
		if (IsEnabled)
		{
			if (EffectSystem.Instance.IsValid(BushEffectHandle))
			{
				EffectSystem.Instance.StopEffectById(BushEffectHandle, "[SceneCharacterTriggerEffect.Disable]", immediately: true);
				BushEffectHandle = 0;
			}
			IsEnabled = false;
			Log.Instance.Info((ELogModule)79, (ELogAuthor)84, "TriggerEffect Disabled", new ReadOnlySpan<(string, object)>(("Owner", (object)Owner)));
		}
	}

	public void Tick()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (IsEnabled && Owner != null)
		{
			CurrentVelocity = ((AActor)Owner).D_GetVelocity();
			VelocityHistory.AddVelocity(Vector.Create(CurrentVelocity.X, CurrentVelocity.Y, CurrentVelocity.Z));
			PlayBushEffect();
			PlayOverlapTriggerEffect();
			CacheData = Data;
		}
	}

	private bool CheckPlayInBushEffect()
	{
		if (!IsReady)
		{
			return false;
		}
		Vector direction = Vector.Create(0.0, 0.0, -1.0);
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
			direction = characterMoveComponent.GravityDirect;
		}
		if (VelocityHistory.GetMaxVelocityDirection(direction) > 500.0)
		{
			return true;
		}
		return false;
	}

	private bool IsBushInteractionEffectEnabled()
	{
		return UKismetSystemLibrary.GetConsoleVariableIntValue("r.Kuro.InteractionEffect.EnableBushInteractionEffect") > 0;
	}

	private FVector GetTreeOutEffectSpawnBoxOffset(FVector spawnBoxOffset)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		FIntVector worldOriginLocation = UGameplayStatics.GetWorldOriginLocation((UObject)(object)Owner);
		return new FVector(spawnBoxOffset.X, spawnBoxOffset.Y, spawnBoxOffset.Z - (float)worldOriginLocation.Z);
	}

	private void PlayBushEffect()
	{
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0768: Unknown result type (might be due to invalid IL or missing references)
		//IL_0792: Unknown result type (might be due to invalid IL or missing references)
		//IL_0797: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0508: Unknown result type (might be due to invalid IL or missing references)
		//IL_053c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0571: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0642: Unknown result type (might be due to invalid IL or missing references)
		//IL_0652: Unknown result type (might be due to invalid IL or missing references)
		//IL_0676: Unknown result type (might be due to invalid IL or missing references)
		//IL_0686: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ed: Expected Obj, but got Unknown
		//IL_087e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0930: Unknown result type (might be due to invalid IL or missing references)
		//IL_0965: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f3: Unknown result type (might be due to invalid IL or missing references)
		if (!IsReady || !IsBushInteractionEffectEnabled() || (UnrealScriptStructProxy)(object)Data == (UnrealScriptStructProxy)null || (UnrealScriptStructProxy)(object)CacheData == (UnrealScriptStructProxy)null)
		{
			return;
		}
		if (Data.bHideOnBush)
		{
			if (EffectSystem.Instance.IsValid(BushEffectHandle))
			{
				EffectSystem.Instance.HandleSeekToTime(BushEffectHandle, (float)CurrentVelocity.Size(), autoLoop: false);
				OneOf<KuroEffectActorHandle, AActor> effectActor = EffectSystem.Instance.GetEffectActor(BushEffectHandle);
				EffectSystem.Instance.GetEffectModel(BushEffectHandle);
				FVectorDouble val = ((AActor)Owner).D_K2_GetActorLocation();
				effectActor.D_K2_SetActorLocation(new FVectorDouble(val.X, val.Y, (double)Data.TriggerHitPoint.Z), bSweep: false, ref PhysicsUtils.Instance.DefaultHitResult, bTeleport: true);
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
				if (characterMoveComponent == null)
				{
					return;
				}
				FVectorDouble val2 = Vector.Create(0.0 - characterMoveComponent.GravityDirect.X, 0.0 - characterMoveComponent.GravityDirect.Y, 0.0 - characterMoveComponent.GravityDirect.Z).ToUeVector(false);
				FVectorDouble val3 = ((AActor)Owner).D_GetActorForwardVector();
				FVectorDouble val4 = UKismetMathLibrary.D_Cross_VectorVector(val2, val3);
				val3 = UKismetMathLibrary.D_Cross_VectorVector(val4, val2);
				effectActor.K2_SetActorRotation(UKismetMathLibrary.D_MakeRotationFromAxes(val3, val4, val2), bTeleportPhysics: true);
			}
			else
			{
				ref FTransformDouble emptyUeTransform = ref EmptyUeTransform;
				FVector triggerHitPoint = Data.TriggerHitPoint;
				FVectorDouble val5 = new FVectorDouble(ref triggerHitPoint);
				emptyUeTransform.SetLocation(ref val5);
				BushEffectHandle = EffectSystem.Instance.SpawnEffect((UObject?)(object)Owner, new Nullable(EmptyUeTransform), "/Game/Aki/Effect/DataAsset/Niagara/Common/Interaction/DA_Fx_HideOnBush_Loop.DA_Fx_HideOnBush_Loop", "[SceneCharacterTriggerEffect.SpawnEffect(BushEffect)]", new EffectContext(null, (UObject?)(object)Owner));
			}
			if (EffectSystem.Instance.IsValid(BushEffectHandle))
			{
				EffectParameterNiagara effectParameterNiagara = new EffectParameterNiagara();
				effectParameterNiagara.UserParameterFloat = new List<(FName, float)>();
				effectParameterNiagara.UserParameterFloat.Add((FNameUtil.GetDynamicFName("LUTIndex").Value, Data.HitBushLUTIndex));
				if ((UnrealScriptStructProxy)(object)Data.BushIEParam != (UnrealScriptStructProxy)null)
				{
					effectParameterNiagara.UserParameterFloat.Add((FNameUtil.GetDynamicFName("BushScale").Value, Data.BushIEParam.SpawnSizeScale));
				}
				EffectSystem.Instance.SetEffectParameterNiagara(BushEffectHandle, effectParameterNiagara);
			}
		}
		if (!Data.bHideOnBush && CacheData.bHideOnBush && CacheData.BushIEParam.BushEffectTypeIndex >= 0)
		{
			FVectorDouble val6 = ((AActor)Owner).D_K2_GetActorLocation();
			FVectorDouble val7 = new FVectorDouble(val6.X, val6.Y, (double)CacheData.TriggerHitPoint.Z);
			EmptyUeTransform.SetLocation(ref val7);
			ref FTransformDouble emptyUeTransform2 = ref EmptyUeTransform;
			FQuat val8 = CurrentVelocity.ToOrientationQuat();
			emptyUeTransform2.SetRotation(ref val8);
			string path = "/Game/Aki/Effect/DataAsset/Niagara/Common/Interaction/DA_Fx_HideOnBush_Out.DA_Fx_HideOnBush_Out";
			if (CacheData.BushIEParam.BushEffectTypeIndex == 1)
			{
				path = "/Game/Aki/Effect/DataAsset/Niagara/Common/Interaction/DA_Fx_HideOnBush_Out_Index1.DA_Fx_HideOnBush_Out_Index1";
			}
			int id = EffectSystem.Instance.SpawnUnloopedEffect((UObject?)(object)Owner, new Nullable(EmptyUeTransform), path, "[SceneCharacterFootprintEffect.SpawnRainFootEffect]");
			CharacterActorComponent? characterActorComponent2 = Owner.CharacterActorComponent;
			object obj2;
			if (characterActorComponent2 == null)
			{
				obj2 = null;
			}
			else
			{
				Entity entity2 = ((EntityComponent)characterActorComponent2).Entity;
				obj2 = ((entity2 != null) ? entity2.GetComponent<CharacterMoveComponent>() : null);
			}
			CharacterMoveComponent characterMoveComponent2 = (CharacterMoveComponent)obj2;
			if (characterMoveComponent2 == null)
			{
				return;
			}
			Vector val9 = Vector.Create(0.0 - characterMoveComponent2.GravityDirect.X, 0.0 - characterMoveComponent2.GravityDirect.Y, 0.0 - characterMoveComponent2.GravityDirect.Z);
			FVectorDouble safeNormal = CurrentVelocity.GetSafeNormal(9.99999993922529E-09);
			double num = MathCommon.Clamp(val9.DotProduct(Vector.Create(safeNormal.X, safeNormal.Y, safeNormal.Z)), 0.0, 1.0);
			num = MathCommon.Lerp(1f, 0.3f, (float)num);
			EffectParameterNiagara effectParameterNiagara2 = new EffectParameterNiagara();
			effectParameterNiagara2.UserParameterFloat = new List<(FName, float)>();
			effectParameterNiagara2.UserParameterVector = new List<(FName, FVector)>();
			effectParameterNiagara2.UserParameterFloat.Add((FNameUtil.GetDynamicFName("VelocityStrength").Value, (float)(Math.Max(CurrentVelocity.Size() / 500.0, 0.3) * num)));
			effectParameterNiagara2.UserParameterFloat.Add((FNameUtil.GetDynamicFName("LUTIndex").Value, CacheData.HitBushLUTIndex));
			effectParameterNiagara2.UserParameterFloat.Add((FNameUtil.GetDynamicFName("SpawnCountScale").Value, CacheData.BushIEParam.SpawnCountScale));
			effectParameterNiagara2.UserParameterFloat.Add((FNameUtil.GetDynamicFName("BushScale").Value, CacheData.BushIEParam.SpawnSizeScale));
			effectParameterNiagara2.UserParameterFloat.Add((FNameUtil.GetDynamicFName("UVIndexBegin").Value, CacheData.BushIEParam.UVIndexBegin));
			effectParameterNiagara2.UserParameterFloat.Add((FNameUtil.GetDynamicFName("UVIndexEnd").Value, CacheData.BushIEParam.UVIndexEnd));
			if (CacheData.BushIEParam.BushEffectTypeIndex != 1)
			{
				effectParameterNiagara2.UserParameterFloat.Add((FNameUtil.GetDynamicFName("LeafTextureIndex").Value, (CacheData.BushIEParam.LeafTextureIndex == 1) ? 1f : 0f));
				effectParameterNiagara2.UserParameterFloat.Add((FNameUtil.GetDynamicFName("LUTTextureIndex").Value, (CacheData.BushIEParam.LUTTextureIndex == 1) ? 1f : 0f));
			}
			effectParameterNiagara2.UserParameterVector.Add((FNameUtil.GetDynamicFName("SpawnBoxExtent").Value, CacheData.BushIEParam.SpawnBoxExtent));
			effectParameterNiagara2.UserParameterVector.Add((FNameUtil.GetDynamicFName("SpawnBoxOffset").Value, CacheData.BushIEParam.SpawnBoxOffset));
			EffectSystem.Instance.SetEffectParameterNiagara(id, effectParameterNiagara2);
			if (EffectSystem.Instance.IsValid(BushEffectHandle))
			{
				int stopHandle = BushEffectHandle;
				TimerSystem.Instance.Delay((TTimerAction)((float deltaTime) =>
				{
					if (EffectSystem.Instance.IsValid(stopHandle))
					{
						EffectSystem.Instance.StopEffectById(stopHandle, "[SceneCharacterWaterEffect.StopEffect]", immediately: true, true);
					}
				}), 1000f, (Stat)null, (string)null, true, 1f);
			}
			BushEffectHandle = 0;
		}
		else
		{
			if (!Data.bHideOnBush || CacheData.bHideOnBush || Data.BushIEParam.BushEffectTypeIndex < 0 || !CheckPlayInBushEffect())
			{
				return;
			}
			string path2 = "/Game/Aki/Effect/DataAsset/Niagara/Common/Interaction/DA_Fx_HideOnBush_RushIn.DA_Fx_HideOnBush_RushIn";
			if (Data.BushIEParam.BushEffectTypeIndex == 1)
			{
				path2 = "/Game/Aki/Effect/DataAsset/Niagara/Common/Interaction/DA_Fx_HideOnBush_RushIn_Index1.DA_Fx_HideOnBush_RushIn_Index1";
			}
			int id2 = EffectSystem.Instance.SpawnUnloopedEffect((UObject?)(object)Owner, new Nullable(MathUtils.Instance.DefaultTransformDouble), path2, "[SceneCharacterFootprintEffect.SpawnRainFootEffect]");
			OneOf<KuroEffectActorHandle, AActor> effectActor2 = EffectSystem.Instance.GetEffectActor(id2);
			if (effectActor2.HasValue && Data.HitBushActor.IsValid(false, false))
			{
				effectActor2.K2_AttachToActor(TWeakObjectPtr<AActor>.op_Implicit(Data.HitBushActor), (Nullable)null, (EAttachmentRule)1, (EAttachmentRule)1, (EAttachmentRule)1, bWeldSimulatedBodies: false);
				effectActor2.D_K2_SetActorRelativeTransform(in MathUtils.Instance.DefaultTransformDouble, bSweep: false, ref PhysicsUtils.Instance.DefaultHitResult, bTeleport: true);
			}
			double num2 = 1.0;
			CharacterActorComponent? characterActorComponent3 = Owner.CharacterActorComponent;
			object obj3;
			if (characterActorComponent3 == null)
			{
				obj3 = null;
			}
			else
			{
				Entity entity3 = ((EntityComponent)characterActorComponent3).Entity;
				obj3 = ((entity3 != null) ? entity3.GetComponent<CharacterBuffComponent>() : null);
			}
			CharacterBuffComponent characterBuffComponent = (CharacterBuffComponent)obj3;
			if (characterBuffComponent != null && characterBuffComponent.HasBuff(640018019L))
			{
				num2 = 3.0;
			}
			EffectParameterNiagara effectParameterNiagara3 = new EffectParameterNiagara();
			effectParameterNiagara3.UserParameterFloat = new List<(FName, float)>();
			effectParameterNiagara3.UserParameterVector = new List<(FName, FVector)>();
			effectParameterNiagara3.UserParameterFloat.Add((FNameUtil.GetDynamicFName("LUTIndex").Value, Data.HitBushLUTIndex));
			if ((UnrealScriptStructProxy)(object)Data.BushIEParam != (UnrealScriptStructProxy)null)
			{
				effectParameterNiagara3.UserParameterFloat.Add((FNameUtil.GetDynamicFName("SpawnCountScale").Value, (float)((double)Data.BushIEParam.SpawnCountScale * num2)));
				effectParameterNiagara3.UserParameterFloat.Add((FNameUtil.GetDynamicFName("BushScale").Value, Data.BushIEParam.SpawnSizeScale));
				effectParameterNiagara3.UserParameterFloat.Add((FNameUtil.GetDynamicFName("UVIndexBegin").Value, Data.BushIEParam.UVIndexBegin));
				effectParameterNiagara3.UserParameterFloat.Add((FNameUtil.GetDynamicFName("UVIndexEnd").Value, Data.BushIEParam.UVIndexEnd));
				if (Data.BushIEParam.BushEffectTypeIndex != 1)
				{
					effectParameterNiagara3.UserParameterFloat.Add((FNameUtil.GetDynamicFName("LeafTextureIndex").Value, (Data.BushIEParam.LeafTextureIndex == 1) ? 1f : 0f));
					effectParameterNiagara3.UserParameterFloat.Add((FNameUtil.GetDynamicFName("LUTTextureIndex").Value, (Data.BushIEParam.LUTTextureIndex == 1) ? 1f : 0f));
				}
				effectParameterNiagara3.UserParameterVector.Add((FNameUtil.GetDynamicFName("SpawnBoxExtent").Value, Data.BushIEParam.SpawnBoxExtent));
				effectParameterNiagara3.UserParameterVector.Add((FNameUtil.GetDynamicFName("SpawnBoxOffset").Value, Data.BushIEParam.SpawnBoxOffset));
			}
			EffectSystem.Instance.SetEffectParameterNiagara(id2, effectParameterNiagara3);
		}
	}

	private void PlayOverlapTriggerEffect()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_041f: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0520: Unknown result type (might be due to invalid IL or missing references)
		//IL_0547: Unknown result type (might be due to invalid IL or missing references)
		//IL_057c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ea: Unknown result type (might be due to invalid IL or missing references)
		if (!IsReady || !IsBushInteractionEffectEnabled() || (UnrealScriptStructProxy)(object)Data == (UnrealScriptStructProxy)null || (UnrealScriptStructProxy)(object)CacheData == (UnrealScriptStructProxy)null || Data.OverlapTriggerMesh || !CacheData.OverlapTriggerMesh || CacheData.BushIEParam.TreeEffectTypeIndex < 0 || CacheData.OverlapTriggerParam0.X != 2f)
		{
			return;
		}
		FVectorDouble val = ((AActor)Owner).D_K2_GetActorLocation();
		FVectorDouble val2 = new FVectorDouble(val.X, val.Y, val.Z);
		EmptyUeTransform.SetLocation(ref val2);
		ref FTransformDouble emptyUeTransform = ref EmptyUeTransform;
		FQuat val3 = CurrentVelocity.ToOrientationQuat();
		emptyUeTransform.SetRotation(ref val3);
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
		if (obj == null)
		{
			return;
		}
		ECharMoveState? eCharMoveState = OwnerStateComponent?.MoveState;
		CharacterActorComponent? characterActorComponent2 = Owner.CharacterActorComponent;
		object obj2;
		if (characterActorComponent2 == null)
		{
			obj2 = null;
		}
		else
		{
			Entity entity2 = ((EntityComponent)characterActorComponent2).Entity;
			obj2 = ((entity2 != null) ? entity2.GetComponent<BaseTagComponent>() : null);
		}
		BaseTagComponent baseTagComponent = (BaseTagComponent)obj2;
		string path = "/Game/Aki/Effect/DataAsset/Niagara/Common/Interaction/DA_Fx_SoaringTreeOut.DA_Fx_SoaringTreeOut";
		if (CacheData.BushIEParam.TreeEffectTypeIndex == 1)
		{
			path = "/Game/Aki/Effect/DataAsset/Niagara/Common/Interaction/DA_Fx_SoaringTreeOutSpecialFoliage.DA_Fx_SoaringTreeOutSpecialFoliage";
		}
		bool flag = SceneCharacterInteractionState.IsAdditionalMechFlying(baseTagComponent);
		bool flag2 = flag && SceneCharacterInteractionState.IsAdditionalMechSprinting(baseTagComponent);
		int num = 0;
		double num2 = 0.0;
		double num3 = 1.0;
		double num4 = 1.0;
		FVector val4 = CacheData.BushIEParam.SpawnBoxOffset;
		EffectParameterNiagara effectParameterNiagara = new EffectParameterNiagara();
		effectParameterNiagara.UserParameterFloat = new List<(FName, float)>();
		effectParameterNiagara.UserParameterVector = new List<(FName, FVector)>();
		int num5;
		if (!((eCharMoveState == ECharMoveState.Soar) | flag) && (baseTagComponent == null || !baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托"])))
		{
			if (baseTagComponent != null && baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.悬浮.冲刺移动"]))
			{
				if (baseTagComponent == null)
				{
					num5 = 0;
				}
				else
				{
					num5 = (baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.AimisiMd10011.状态.主控机甲"]) ? 1 : 0);
					if (num5 != 0)
					{
						goto IL_0237;
					}
				}
			}
			else
			{
				num5 = 0;
			}
			num = EffectSystem.Instance.SpawnUnloopedEffect((UObject?)(object)Owner, new Nullable(EmptyUeTransform), "/Game/Aki/Effect/DataAsset/Niagara/Common/Interaction/DA_Fx_HideOnBush_Out.DA_Fx_HideOnBush_Out", "[SceneEffect.SpawnTriggerBushEffect]");
			num2 = Math.Max(CurrentVelocity.Size() / 500.0, 0.3);
			val4 = GetTreeOutEffectSpawnBoxOffset(val4);
			goto IL_0357;
		}
		num5 = 1;
		goto IL_0237;
		IL_0237:
		num = EffectSystem.Instance.SpawnUnloopedEffect((UObject?)(object)Owner, new Nullable(EmptyUeTransform), path, "[SceneEffect.SpawnTriggerSoaringTreeEffect]");
		num2 = Math.Max(CurrentVelocity.Size() / 500.0, 1.0) * (double)CacheData.BushIEParam.SoaringSpeedScale;
		num3 = CacheData.BushIEParam.SoaringSpawnSizeScale;
		num4 = CacheData.BushIEParam.SoaringSpawnCountScale;
		if (flag2)
		{
			num2 *= 1.2;
			num3 *= 1.2;
			num4 *= 1.2;
		}
		goto IL_0357;
		IL_0357:
		if (num5 == 0 || CacheData.BushIEParam.TreeEffectTypeIndex != 1)
		{
			effectParameterNiagara.UserParameterFloat.Add((FNameUtil.GetDynamicFName("LeafTextureIndex").Value, (CacheData.BushIEParam.LeafTextureIndex == 1) ? 1f : 0f));
		}
		effectParameterNiagara.UserParameterFloat.Add((FNameUtil.GetDynamicFName("VelocityStrength").Value, (float)num2));
		effectParameterNiagara.UserParameterFloat.Add((FNameUtil.GetDynamicFName("LifeTimeScale").Value, CacheData.BushIEParam.SoaringLifeTimeScale));
		effectParameterNiagara.UserParameterFloat.Add((FNameUtil.GetDynamicFName("LUTIndex").Value, CacheData.HitBushLUTIndex));
		effectParameterNiagara.UserParameterFloat.Add((FNameUtil.GetDynamicFName("LUTTextureIndex").Value, (CacheData.BushIEParam.LUTTextureIndex == 1) ? 1f : 0f));
		effectParameterNiagara.UserParameterFloat.Add((FNameUtil.GetDynamicFName("SpawnCountScale").Value, CacheData.BushIEParam.SpawnCountScale));
		effectParameterNiagara.UserParameterFloat.Add((FNameUtil.GetDynamicFName("BushScale").Value, CacheData.BushIEParam.SpawnSizeScale));
		effectParameterNiagara.UserParameterFloat.Add((FNameUtil.GetDynamicFName("SoaringScale").Value, (float)num3));
		effectParameterNiagara.UserParameterFloat.Add((FNameUtil.GetDynamicFName("SoaringCountScale").Value, (float)num4));
		effectParameterNiagara.UserParameterFloat.Add((FNameUtil.GetDynamicFName("UVIndexBegin").Value, CacheData.BushIEParam.UVIndexBegin));
		effectParameterNiagara.UserParameterFloat.Add((FNameUtil.GetDynamicFName("UVIndexEnd").Value, CacheData.BushIEParam.UVIndexEnd));
		effectParameterNiagara.UserParameterVector.Add((FNameUtil.GetDynamicFName("SpawnBoxExtent").Value, CacheData.BushIEParam.SpawnBoxExtent));
		effectParameterNiagara.UserParameterVector.Add((FNameUtil.GetDynamicFName("SpawnBoxOffset").Value, val4));
		EffectSystem.Instance.SetEffectParameterNiagara(num, effectParameterNiagara);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("UVIndexBegin", CacheData.BushIEParam.UVIndexBegin);
		buffer[1] = ("UVIndexEnd", CacheData.BushIEParam.UVIndexEnd);
		buffer[2] = ("SoaringScale", num3);
		buffer[3] = ("SoaringCountScale", num4);
		instance.Info((ELogModule)79, (ELogAuthor)84, "SoarEffect DebugMessage", (ReadOnlySpan<(string, object)>)buffer);
	}

	public SceneCharacterTriggerEffect()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
	}
}
