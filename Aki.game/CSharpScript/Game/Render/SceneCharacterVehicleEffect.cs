using System;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Utils;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class SceneCharacterVehicleEffect
{
	private const string MOTOR_DANQI = "/Game/Aki/Effect/DataAsset/Niagara/Common/Water/DA_Fx_SI3_Water_Moto_Danqi.DA_Fx_SI3_Water_Moto_Danqi";

	private const string MOTOR_PUTONG = "/Game/Aki/Effect/DataAsset/Niagara/Common/Water/DA_Fx_SI3_Water_Moto_Putong.DA_Fx_SI3_Water_Moto_Putong";

	private const string MOTOR_SHACHEN = "/Game/Aki/Effect/DataAsset/Niagara/Common/Snow/DA_Fx_Sl3_Moto_ShaChen.DA_Fx_Sl3_Moto_ShaChen";

	private const string MOTOR_FALL_IN = "/Game/Aki/Effect/DataAsset/Niagara/Common/Water/DA_Fx_SI3_Water_Moto_Fall.DA_Fx_SI3_Water_Moto_Fall";

	private const string MOTOR_SCREEN = "/Game/Aki/Effect/DataAsset/Niagara/Common/Snow/DA_Fx_Sl3_Motuo_Screen01.DA_Fx_Sl3_Motuo_Screen01";

	private const string ICE_DQ = "/Game/Aki/Effect/DataAsset/Niagara/Common/Snow/DA_Fx_Sl3_Moto_Ice_DQ.DA_Fx_Sl3_Moto_Ice_DQ";

	private const string ICE_PT = "/Game/Aki/Effect/DataAsset/Niagara/Common/Snow/DA_Fx_Sl3_Moto_Ice_PT.DA_Fx_Sl3_Moto_Ice_PT";

	private const string ICE_SP_L = "/Game/Aki/Effect/DataAsset/Niagara/Common/Snow/DA_Fx_Sl3_Moto_Ice_SP_L.DA_Fx_Sl3_Moto_Ice_SP_L";

	private const string ICE_SP_R = "/Game/Aki/Effect/DataAsset/Niagara/Common/Snow/DA_Fx_Sl3_Moto_Ice_SP_R.DA_Fx_Sl3_Moto_Ice_SP_R";

	private const string ICE_ST = "/Game/Aki/Effect/DataAsset/Niagara/Common/Snow/DA_Fx_Sl3_Moto_Ice_ST.DA_Fx_Sl3_Moto_Ice_ST";

	private const string SNOW_DQ = "/Game/Aki/Effect/DataAsset/Niagara/Common/Snow/DA_Fx_Sl3_Moto_Snow_DQ.DA_Fx_Sl3_Moto_Snow_DQ";

	private const string SNOW_PT = "/Game/Aki/Effect/DataAsset/Niagara/Common/Snow/DA_Fx_Sl3_Moto_Snow_PT.DA_Fx_Sl3_Moto_Snow_PT";

	private const string SNOW_SP_L = "/Game/Aki/Effect/DataAsset/Niagara/Common/Snow/DA_Fx_Sl3_Moto_Snow_SP_L.DA_Fx_Sl3_Moto_Snow_SP_L";

	private const string SNOW_SP_R = "/Game/Aki/Effect/DataAsset/Niagara/Common/Snow/DA_Fx_Sl3_Moto_Snow_SP_R.DA_Fx_Sl3_Moto_Snow_SP_R";

	private const string SNOW_ST = "/Game/Aki/Effect/DataAsset/Niagara/Common/Snow/DA_Fx_Sl3_Moto_Snow_ST.DA_Fx_Sl3_Moto_Snow_ST";

	private const string MOTOR_LIGHT_RAIL = "/Game/Aki/Effect/EffectGroup/BigWorld/3_3AnYuan/DA_Fx_Group_Sl2_AY_Glg_MT.DA_Fx_Group_Sl2_AY_Glg_MT";

	private const string MOTOR_XU_ZHI_CUBE = "/Game/Aki/Effect/EffectGroup/BigWorld/3_3AnYuan/DA_Fx_Group_Sl2_AY_3_3_Motuo_Trail.DA_Fx_Group_Sl2_AY_3_3_Motuo_Trail";

	private const double MOTOR_EFFECT_SPEED_CLAMP = 100.0;

	public TsBaseCharacter? Owner;

	public bool IsReady;

	public bool IsEnabled;

	protected int MotorAttachHandle;

	protected string MotorAttachHandlePath = "";

	protected int MotorScreenHandle;

	protected string MotorScreenHandlePath = "";

	protected double CacheMaxSpeed;

	protected FTransformDouble EmptyUeTransform = new FTransformDouble();

	protected bool IsMotorState;

	protected bool FindNoWaterPhysicalMaterial;

	public bool IsVehicleWaterState;

	public bool IsBlackWave;

	protected FKuroEnviInteractionData? EnviData;

	public void Start(TsBaseCharacter owner)
	{
		if (((UnrealObject)owner).IsValid())
		{
			Owner = owner;
			IsReady = true;
			Log.Instance.Info((ELogModule)77, (ELogAuthor)84, "VehicleEffect Start", new ReadOnlySpan<(string, object)>(("Owner", (object)owner)));
		}
	}

	public void Enable()
	{
		if (IsReady)
		{
			IsEnabled = true;
			Log.Instance.Info((ELogModule)77, (ELogAuthor)84, "WaterEffect Enabled", new ReadOnlySpan<(string, object)>(("Owner", (object)Owner)));
		}
	}

	public void Disable()
	{
		if (IsEnabled)
		{
			if (EffectSystem.Instance.IsValid(MotorAttachHandle))
			{
				EffectSystem.Instance.StopEffectById(MotorAttachHandle, "[SceneCharacterWaterEffect.Disable]", immediately: true);
				MotorAttachHandle = 0;
			}
			if (EffectSystem.Instance.IsValid(MotorScreenHandle))
			{
				EffectSystem.Instance.StopEffectById(MotorScreenHandle, "[SceneCharacterWaterEffect.Disable]", immediately: true);
				MotorScreenHandle = 0;
			}
			MotorAttachHandlePath = "";
			MotorScreenHandlePath = "";
			IsEnabled = false;
			Log.Instance.Info((ELogModule)77, (ELogAuthor)84, "WaterEffect Disabled", new ReadOnlySpan<(string, object)>(("Owner", (object)Owner)));
		}
	}

	public void Tick()
	{
		if (IsEnabled && !IsVehicleWaterState && (MotorAttachHandlePath == "/Game/Aki/Effect/DataAsset/Niagara/Common/Water/DA_Fx_SI3_Water_Moto_Putong.DA_Fx_SI3_Water_Moto_Putong" || MotorAttachHandlePath == "/Game/Aki/Effect/DataAsset/Niagara/Common/Water/DA_Fx_SI3_Water_Moto_Danqi.DA_Fx_SI3_Water_Moto_Danqi"))
		{
			StopMotorAttachEffect();
		}
	}

	public void SetStateInWaterEnviData(FKuroEnviInteractionData? enviData)
	{
		if (!IsEnabled || (UnrealScriptStructProxy)(object)enviData == (UnrealScriptStructProxy)null)
		{
			return;
		}
		EnviData = enviData;
		if (IsMotorState)
		{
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
			if (obj != null && ((BaseTagComponent)obj).HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.冲刺"]))
			{
				if (!FindNoWaterPhysicalMaterial)
				{
					SpawnMotorAttachEffect("/Game/Aki/Effect/DataAsset/Niagara/Common/Water/DA_Fx_SI3_Water_Moto_Danqi.DA_Fx_SI3_Water_Moto_Danqi");
				}
			}
			else if (CacheMaxSpeed > 100.0)
			{
				if (!FindNoWaterPhysicalMaterial)
				{
					SpawnMotorAttachEffect("/Game/Aki/Effect/DataAsset/Niagara/Common/Water/DA_Fx_SI3_Water_Moto_Putong.DA_Fx_SI3_Water_Moto_Putong");
				}
			}
			else
			{
				StopMotorAttachEffect();
			}
		}
		string screenEffectPath = GetScreenEffectPath(enviData);
		UpdateMotorScreenEffect(screenEffectPath);
	}

	public void UpdateVehicleEffectData(FKuroEnviInteractionData? enviData, bool motorState, double cacheMaxSpeed, bool isBlackWave)
	{
		if (!IsEnabled || (UnrealScriptStructProxy)(object)enviData == (UnrealScriptStructProxy)null || Owner == null)
		{
			return;
		}
		IsMotorState = motorState;
		CacheMaxSpeed = cacheMaxSpeed;
		IsBlackWave = isBlackWave;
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
		string attachEffectPath = GetAttachEffectPath(enviData);
		if (IsMotorState && (baseTagComponent == null || !baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.状态.空中状态"])) && attachEffectPath != "")
		{
			if (CacheMaxSpeed > 100.0 && !enviData.bInWater)
			{
				SpawnMotorAttachEffect(attachEffectPath);
			}
			else if (IsPlayingAttachEffectButNotWater())
			{
				StopMotorAttachEffect();
			}
		}
		else if (IsPlayingAttachEffectButNotWater())
		{
			StopMotorAttachEffect();
		}
		FindNoWaterPhysicalMaterial = enviData.HitPhysicMaterialArray.Contains("DynamicWater");
		string screenEffectPath = GetScreenEffectPath(enviData);
		UpdateMotorScreenEffect(screenEffectPath);
	}

	public void OnFallInWater(Vector location, Vector normal)
	{
		if (IsEnabled)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Owner", ((UnrealUObject)Owner).GetName());
			buffer[1] = ("vel", CacheMaxSpeed);
			instance.Info((ELogModule)77, (ELogAuthor)84, "VehicleEffect Spawn Fall In Water", (ReadOnlySpan<(string, object)>)buffer);
			SpawnFallEffect(location, normal);
		}
	}

	protected void StopMotorAttachEffect()
	{
		int motorAttachHandle = MotorAttachHandle;
		if (motorAttachHandle != 0 && EffectSystem.Instance.IsValid(motorAttachHandle))
		{
			EffectSystem.Instance.StopEffectById(motorAttachHandle, "[SceneCharacterWaterEffect.StopMotorAttachEffect]", immediately: false);
		}
		MotorAttachHandle = 0;
		MotorAttachHandlePath = "";
	}

	protected void StopMotorScreenEffect()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected Obj, but got Unknown
		int effectHandle = MotorScreenHandle;
		if (effectHandle != 0 && EffectSystem.Instance.IsValid(effectHandle))
		{
			TimerSystem.Instance.Delay((TTimerAction)((float deltaTime) =>
			{
				if (EffectSystem.Instance.IsValid(effectHandle))
				{
					EffectSystem.Instance.StopEffectById(effectHandle, "[SceneCharacterVehicleEffect.StopMotorScreenEffect]", immediately: false);
				}
			}), 20f, (Stat)null, (string)null, true, 1f);
		}
		MotorScreenHandle = 0;
		MotorScreenHandlePath = "";
	}

	protected void SpawnMotorAttachEffect(string effectDataPath)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		if (IsBlackWave || CacheMaxSpeed < 100.0 || Owner == null || (EffectSystem.Instance.IsValid(MotorAttachHandle) && !(MotorAttachHandlePath != effectDataPath)))
		{
			return;
		}
		StopMotorAttachEffect();
		MotorAttachHandle = EffectSystem.Instance.SpawnEffect((UObject?)(object)Owner, new Nullable(EmptyUeTransform), effectDataPath, "[SceneCharacterWaterEffect.SpawnMotorAttachEffect]", new EffectContext(null, (UObject?)(object)Owner), EEffectType.Fight);
		if (EffectSystem.Instance.IsValid(MotorAttachHandle))
		{
			OneOf<KuroEffectActorHandle, AActor> effectActor = EffectSystem.Instance.GetEffectActor(MotorAttachHandle);
			if (effectActor.HasValue)
			{
				effectActor.K2_AttachToActor((AActor?)(object)Owner, (Nullable)null, (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, bWeldSimulatedBodies: false);
				FTransformDouble relativeTransform = new FTransformDouble();
				FVectorDouble val = new FVectorDouble(0.0, 0.0, -80.0);
				relativeTransform.SetLocation(ref val);
				effectActor.D_K2_SetActorRelativeTransform(in relativeTransform, bSweep: false, ref PhysicsUtils.Instance.DefaultHitResult, bTeleport: true);
			}
			MotorAttachHandlePath = effectDataPath;
		}
	}

	protected string GetScreenEffectPath(FKuroEnviInteractionData enviData)
	{
		if (Owner == null || !IsMotorState)
		{
			return "";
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
			obj = ((entity != null) ? entity.GetComponent<BaseTagComponent>() : null);
		}
		BaseTagComponent baseTagComponent = (BaseTagComponent)obj;
		if (baseTagComponent != null && baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.冲刺"]) && enviData.bInWater && !FindNoWaterPhysicalMaterial && (baseTagComponent == null || !baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["GameplayEffect.ShieldWaterMoveEffect"])))
		{
			return "/Game/Aki/Effect/DataAsset/Niagara/Common/Snow/DA_Fx_Sl3_Motuo_Screen01.DA_Fx_Sl3_Motuo_Screen01";
		}
		return "";
	}

	protected void UpdateMotorScreenEffect(string screenEffectPath)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		if (IsBlackWave || CacheMaxSpeed < 100.0 || Owner == null)
		{
			screenEffectPath = "";
		}
		if (screenEffectPath == "")
		{
			if (EffectSystem.Instance.IsValid(MotorScreenHandle))
			{
				StopMotorScreenEffect();
			}
		}
		else
		{
			if (EffectSystem.Instance.IsValid(MotorScreenHandle) && MotorScreenHandlePath == screenEffectPath)
			{
				return;
			}
			StopMotorScreenEffect();
			MotorScreenHandle = EffectSystem.Instance.SpawnEffect((UObject?)(object)Owner, new Nullable(EmptyUeTransform), screenEffectPath, "[SceneCharacterVehicleEffect.UpdateMotorScreenEffect]", new EffectContext(null, (UObject?)(object)Owner), EEffectType.Fight);
			if (EffectSystem.Instance.IsValid(MotorScreenHandle))
			{
				OneOf<KuroEffectActorHandle, AActor> effectActor = EffectSystem.Instance.GetEffectActor(MotorScreenHandle);
				if (effectActor.HasValue)
				{
					effectActor.K2_AttachToActor((AActor?)(object)Owner, (Nullable)null, (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, bWeldSimulatedBodies: false);
				}
				MotorScreenHandlePath = screenEffectPath;
			}
		}
	}

	protected int SpawnFallEffect(Vector location, Vector normal)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (FindNoWaterPhysicalMaterial)
		{
			return -1;
		}
		ref FTransformDouble emptyUeTransform = ref EmptyUeTransform;
		FVectorDouble val = location.ToUeVector(false);
		emptyUeTransform.SetLocation(ref val);
		ref FTransformDouble emptyUeTransform2 = ref EmptyUeTransform;
		val = normal.ToUeVector(false);
		FRotator val2 = UKismetMathLibrary.D_MakeRotFromZ(ref val);
		FQuat val3 = val2.Quaternion();
		emptyUeTransform2.SetRotation(ref val3);
		return EffectSystem.Instance.SpawnUnloopedEffect((UObject?)(object)GlobalData.World, new Nullable(EmptyUeTransform), "/Game/Aki/Effect/DataAsset/Niagara/Common/Water/DA_Fx_SI3_Water_Moto_Fall.DA_Fx_SI3_Water_Moto_Fall", "[SceneCharacterVehicleEffect.SpawnFallEffect]", new EffectContext(null, (UObject?)(object)Owner));
	}

	protected string GetAttachEffectPath(FKuroEnviInteractionData enviData)
	{
		string result = "";
		if ((enviData.HitPhysicMaterialArray.Contains("DirtLand") || enviData.HitPhysicMaterialArray.Contains("SoilLand")) && !enviData.HitPhysicMaterialArray.Contains("Highway"))
		{
			result = "/Game/Aki/Effect/DataAsset/Niagara/Common/Snow/DA_Fx_Sl3_Moto_ShaChen.DA_Fx_Sl3_Moto_ShaChen";
		}
		if (Owner != null)
		{
			if (enviData.HitPhysicMaterialArray.Contains("SnowLand") || enviData.HitPhysicMaterialArray.Contains("PM_LandThickSnow"))
			{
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
				object obj2 = obj;
				result = ((obj2 == null || !((BaseTagComponent)obj2).HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.冲刺"])) ? "/Game/Aki/Effect/DataAsset/Niagara/Common/Snow/DA_Fx_Sl3_Moto_Snow_PT.DA_Fx_Sl3_Moto_Snow_PT" : "/Game/Aki/Effect/DataAsset/Niagara/Common/Snow/DA_Fx_Sl3_Moto_Snow_DQ.DA_Fx_Sl3_Moto_Snow_DQ");
				object obj3 = obj;
				if (obj3 != null && ((BaseTagComponent)obj3).HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.漂移"]))
				{
					result = ((!DriftingLift()) ? "/Game/Aki/Effect/DataAsset/Niagara/Common/Snow/DA_Fx_Sl3_Moto_Snow_SP_R.DA_Fx_Sl3_Moto_Snow_SP_R" : "/Game/Aki/Effect/DataAsset/Niagara/Common/Snow/DA_Fx_Sl3_Moto_Snow_SP_L.DA_Fx_Sl3_Moto_Snow_SP_L");
				}
				if (obj != null && ((BaseTagComponent)obj).HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.烧胎"]))
				{
					result = "/Game/Aki/Effect/DataAsset/Niagara/Common/Snow/DA_Fx_Sl3_Moto_Snow_ST.DA_Fx_Sl3_Moto_Snow_ST";
				}
			}
			else if (enviData.HitTagArray.Contains("ObjTrail"))
			{
				CharacterActorComponent? characterActorComponent2 = Owner.CharacterActorComponent;
				object obj4;
				if (characterActorComponent2 == null)
				{
					obj4 = null;
				}
				else
				{
					Entity entity2 = ((EntityComponent)characterActorComponent2).Entity;
					obj4 = ((entity2 != null) ? entity2.GetComponent<BaseTagComponent>() : null);
				}
				object obj5 = obj4;
				result = ((obj5 == null || !((BaseTagComponent)obj5).HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.冲刺"])) ? "/Game/Aki/Effect/DataAsset/Niagara/Common/Snow/DA_Fx_Sl3_Moto_Ice_PT.DA_Fx_Sl3_Moto_Ice_PT" : "/Game/Aki/Effect/DataAsset/Niagara/Common/Snow/DA_Fx_Sl3_Moto_Ice_DQ.DA_Fx_Sl3_Moto_Ice_DQ");
				object obj6 = obj4;
				if (obj6 != null && ((BaseTagComponent)obj6).HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.漂移"]))
				{
					result = ((!DriftingLift()) ? "/Game/Aki/Effect/DataAsset/Niagara/Common/Snow/DA_Fx_Sl3_Moto_Ice_SP_R.DA_Fx_Sl3_Moto_Ice_SP_R" : "/Game/Aki/Effect/DataAsset/Niagara/Common/Snow/DA_Fx_Sl3_Moto_Ice_SP_L.DA_Fx_Sl3_Moto_Ice_SP_L");
				}
				if (obj4 != null && ((BaseTagComponent)obj4).HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.烧胎"]))
				{
					result = "/Game/Aki/Effect/DataAsset/Niagara/Common/Snow/DA_Fx_Sl3_Moto_Ice_ST.DA_Fx_Sl3_Moto_Ice_ST";
				}
			}
			if (enviData.HitPhysicMaterialArray.Contains("LightRail"))
			{
				result = "/Game/Aki/Effect/EffectGroup/BigWorld/3_3AnYuan/DA_Fx_Group_Sl2_AY_Glg_MT.DA_Fx_Group_Sl2_AY_Glg_MT";
			}
			else if (enviData.HitPhysicMaterialArray.Contains("XuZhiCube"))
			{
				result = "/Game/Aki/Effect/EffectGroup/BigWorld/3_3AnYuan/DA_Fx_Group_Sl2_AY_3_3_Motuo_Trail.DA_Fx_Group_Sl2_AY_3_3_Motuo_Trail";
			}
		}
		return result;
	}

	protected bool IsPlayingAttachEffectButNotWater()
	{
		if (MotorAttachHandlePath != "" && MotorAttachHandlePath != "/Game/Aki/Effect/DataAsset/Niagara/Common/Water/DA_Fx_SI3_Water_Moto_Putong.DA_Fx_SI3_Water_Moto_Putong")
		{
			return MotorAttachHandlePath != "/Game/Aki/Effect/DataAsset/Niagara/Common/Water/DA_Fx_SI3_Water_Moto_Danqi.DA_Fx_SI3_Water_Moto_Danqi";
		}
		return false;
	}

	protected bool DriftingLift()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ((AActor)Owner).K2_GetActorRotation().Roll < 0f;
	}

	public SceneCharacterVehicleEffect()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
	}
}
