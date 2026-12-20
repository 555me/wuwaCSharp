using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol.Summon;
using AkiClient.Game.Aki.Character.Vehicle.Motor;
using AkiClient.Game.Aki.Data.Level.Vehicle;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Vehicle.Motorcycle;

public class MotorcyclePerformComponent : VehiclePerformComponent, IStaticVariableResetter
{
	private const float MIN_NPC_DITHER_RADIUS = 20f;

	private const float MAX_NPC_DITHER_RADIUS = 200f;

	private const float REMOVE_DITHER_ENTITY_DIST_SQUARED = 250000f;

	private static readonly FName SmallItemTag;

	private const double SMALL_ITEM_TRACE_INTERVAL = 500.0;

	private const float SMALL_ITEM_TRACE_SPEED_THRESHOLD = 1000f;

	private VehicleBuffComponent? BuffComp;

	protected int SetNoDriverFrame;

	private readonly List<long> DrivingBuffs = new List<long>();

	private bool DrivingBuffActivatingInternal;

	private readonly Dictionary<EMotorPart, long> HitBuffMap = new Dictionary<EMotorPart, long>();

	private readonly List<(float, long)> DayTimeBuffs = new List<(float, long)>();

	private long OverlapSmallObjectEffectBuff;

	private HashSet<UStaticMeshComponent> DetectedSmallItemComponents = new HashSet<UStaticMeshComponent>();

	private HashSet<UStaticMeshComponent> PendingSmallItemComponents = new HashSet<UStaticMeshComponent>();

	private UTraceCapsuleElement? SmallItemTraceElement;

	private double NextSmallItemTraceTime;

	private int HourInternal = -1;

	private long CurrentHourEffectInternal;

	private float LaunchSpeedFadeTimeInternal;

	private float LaunchVehicleSpeedAddRatioInternal = 1f;

	private UCurveFloat? LaunchSpeedFadeCurveInternal;

	private double NextResetSeatTransTime;

	protected float DitherNpcRadius = 20f;

	protected UCurveFloat? DitherDepthCurve;

	protected float DitherCapsuleHalfHeight;

	protected float DitherCapsuleRadius;

	protected Transform DitherCapsuleRelativeTrans = Transform.Create();

	protected Vector CapsulePointA = Vector.Create();

	protected Vector CapsulePointB = Vector.Create();

	protected float DitherRemoveDistSquared = 250000f;

	protected HashSet<TsBaseCharacter> PendingDitherActorSet = new HashSet<TsBaseCharacter>();

	public bool EnableDither;

	public static bool DitherDebugMode;

	protected bool DrivingBuffActivating
	{
		get
		{
			return DrivingBuffActivatingInternal;
		}
		set
		{
			if (DrivingBuffActivatingInternal == value)
			{
				return;
			}
			DrivingBuffActivatingInternal = value;
			VehicleActorComponent? actorComp = ActorComp;
			if (actorComp == null || !actorComp.IsAutonomousProxy)
			{
				return;
			}
			if (value)
			{
				foreach (long drivingBuff in DrivingBuffs)
				{
					BuffComp?.AddBuff(drivingBuff, new AddBuffParam
					{
						InstigatorId = BuffComp.CreatureDataId,
						Reason = "常驻buffs"
					});
				}
				return;
			}
			foreach (long drivingBuff2 in DrivingBuffs)
			{
				BuffComp?.RemoveBuff(drivingBuff2, -1, "常驻buffs");
			}
		}
	}

	protected int Hour
	{
		get
		{
			return HourInternal;
		}
		set
		{
			if (HourInternal == value)
			{
				return;
			}
			HourInternal = value;
			if (value < 0)
			{
				CurrentHourEffect = 0L;
				return;
			}
			foreach (var (num, currentHourEffect) in DayTimeBuffs)
			{
				if ((float)value < num)
				{
					CurrentHourEffect = currentHourEffect;
					break;
				}
			}
		}
	}

	protected long CurrentHourEffect
	{
		get
		{
			return CurrentHourEffectInternal;
		}
		set
		{
			if (CurrentHourEffectInternal != value)
			{
				if (CurrentHourEffectInternal > 0)
				{
					BuffComp?.RemoveBuff(CurrentHourEffectInternal, -1, "时间buff");
				}
				CurrentHourEffectInternal = value;
				if (CurrentHourEffectInternal > 0)
				{
					BuffComp?.AddBuff(CurrentHourEffectInternal, new AddBuffParam
					{
						InstigatorId = BuffComp.CreatureDataId,
						Reason = "时间buff"
					});
				}
			}
		}
	}

	public float LaunchSpeedFadeTime => LaunchSpeedFadeTimeInternal;

	public float LaunchVehicleSpeedAddRatio => LaunchVehicleSpeedAddRatioInternal;

	public UCurveFloat? LaunchSpeedFadeCurve => LaunchSpeedFadeCurveInternal;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedPostActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedTickInternal => true;

	public override bool NeedAfterTickInternal => true;

	static MotorcyclePerformComponent()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		SmallItemTag = new FName("SMALL_ITEM");
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	protected override bool OnStart()
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		bool result = base.OnStart();
		BuffComp = ((EntityComponent)this).Entity.GetComponent<VehicleBuffComponent>();
		InitMotorcycleDither();
		if (!(((EntityComponent)this).Entity.GetComponent<BaseVehiclePerformComponent>()?.Config?.Asset is BP_MotorConfig_C bP_MotorConfig_C))
		{
			return result;
		}
		TArray<long> 常驻buffs = bP_MotorConfig_C.常驻buffs;
		DrivingBuffs.Clear();
		for (int num = 常驻buffs.Num() - 1; num >= 0; num--)
		{
			DrivingBuffs.Add(常驻buffs.Get(num));
		}
		HitBuffMap.Clear();
		Enumerator<EMotorPart, long> enumerator = bP_MotorConfig_C.撞击buff.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				var (key, value) = enumerator.Current;
				HitBuffMap[key] = value;
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		DayTimeBuffs.Clear();
		Enumerator<SFloatThresholdAndBuff> enumerator2 = bP_MotorConfig_C.时段buff.GetEnumerator();
		try
		{
			while (enumerator2.MoveNext())
			{
				SFloatThresholdAndBuff current = enumerator2.Current;
				DayTimeBuffs.Add((current.Threshold, current.BuffId));
			}
		}
		finally
		{
			((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
		}
		OverlapSmallObjectEffectBuff = bP_MotorConfig_C.和小物件重合时的特效Buff;
		LaunchSpeedFadeTimeInternal = bP_MotorConfig_C.叠加速度衰减时间;
		LaunchSpeedFadeCurveInternal = bP_MotorConfig_C.叠加速度衰减曲线;
		LaunchVehicleSpeedAddRatioInternal = bP_MotorConfig_C.载具速度叠加比例;
		EventSystem.Instance.AddWithTarget<Entity, Entity>(((EntityComponent)this).Entity, EEventName.OnVehicleDriverChange, OnVehicleDriverChange);
		return result;
	}

	protected override bool OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget<Entity, Entity>(((EntityComponent)this).Entity, EEventName.OnVehicleDriverChange, OnVehicleDriverChange);
		return base.OnEnd();
	}

	private void OnVehicleDriverChange(Entity? oldDriver, Entity? newDriver)
	{
		if (newDriver != null)
		{
			DrivingBuffActivating = true;
			return;
		}
		DrivingBuffActivating = false;
		Hour = -1;
	}

	protected override void OnTick(float delta)
	{
		base.OnTick(delta);
		if (Driver != null && TimeOfDayModel.Instance != null)
		{
			Hour = (int)Math.Floor(TimeOfDayModel.Instance.GameTime.Hour);
		}
		else
		{
			Hour = -1;
		}
		HandlePendingDitherActor();
		HandleSmallItemTrace();
		if (!(NextResetSeatTransTime < Time.Instance.Now))
		{
			return;
		}
		NextResetSeatTransTime = Time.Instance.Now + 3000.0;
		foreach (var (_, vehiclePassengerInfo2) in PassengerInfoMap)
		{
			Entity? passengerEntity = vehiclePassengerInfo2.PassengerEntity;
			UeMovementTickManageComponent obj = ((passengerEntity != null) ? passengerEntity.GetComponent<UeMovementTickManageComponent>() : null);
			if (obj == null || !((EntityComponent)obj).Active)
			{
				Entity? passengerEntity2 = vehiclePassengerInfo2.PassengerEntity;
				((passengerEntity2 != null) ? passengerEntity2.GetComponent<CharacterDriveVehicleComponent>() : null)?.MotorCheckAndResetRelativeTransform();
			}
		}
	}

	protected override void OnSetDriver()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		base.OnSetDriver();
		if (AnimComp?.MainAnimInstance != null && AnimComp.MainAnimInstance is UKuroAnimInstanceVehicle)
		{
			Entity? driverInternal = DriverInternal;
			CharacterActorComponent obj = ((driverInternal != null) ? driverInternal.GetComponent<CharacterActorComponent>() : null);
			((UKuroAnimInstanceVehicle)AnimComp.MainAnimInstance).SetDriver((ABaseCharacter)(object)obj?.Actor);
			((UAnimInstance)(UKuroAnimInstanceVehicle)AnimComp.MainAnimInstance).ConsumeExtractedRootMotion(1f);
		}
		if (Driver == null)
		{
			SetNoDriverFrame = Time.Instance.Frame;
		}
		else
		{
			if (Time.Instance.Frame == SetNoDriverFrame)
			{
				return;
			}
			VehicleActorComponent? actorComp = ActorComp;
			UKuroVehicleMovementComponent val = ((actorComp != null) ? ((AKuroBaseVehicle)actorComp.Actor).VehicleMovementComponent : null);
			if (val != null)
			{
				((UMovementComponent)val).Velocity = Vector.ZeroVector;
				val.SetMotorRotateSpeed(Vector.ZeroVector, 0f);
			}
			VehicleActorComponent? actorComp2 = ActorComp;
			if (actorComp2 != null)
			{
				UKuroVehicleMovementComponent vehicleMovementComponent = ((AKuroBaseVehicle)actorComp2.Actor).VehicleMovementComponent;
				if (vehicleMovementComponent != null)
				{
					vehicleMovementComponent.ResetMotorcycle();
				}
			}
		}
	}

	protected void RefreshSummonedEntity(VehiclePassengerInfo info, bool isEnter)
	{
		EntityHandle summonedEntity = PhantomUtil.GetSummonedEntity(((EntityComponent)this).Entity, (ESummonType)5);
		if (summonedEntity != null)
		{
			Entity? passengerEntity = info.PassengerEntity;
			int? num = ((passengerEntity == null) ? ((int?)null) : passengerEntity.CheckGetComponent<CreatureDataComponent>()?.GetPlayerId());
			if (num.HasValue && !(num <= 0))
			{
				WorldEntity? playerEntity = FormationDataController.Instance.GetPlayerEntity(num.Value);
				((playerEntity != null) ? ((Entity)playerEntity).CheckGetComponent<PlayerFollowableComponent>() : null)?.UpdatePlayerFollowers(new PlayerFollowerItemInfo[1]
				{
					new PlayerFollowerItemInfo
					{
						Type = 666,
						EntityId = (isEnter ? summonedEntity.CreatureDataId : 0)
					}
				});
			}
		}
	}

	protected override void EnterVehiclePerform(VehiclePassengerInfo info)
	{
		base.EnterVehiclePerform(info);
		RefreshSummonedEntity(info, isEnter: true);
		SetDitherEnable(info, enable: true);
	}

	protected override void LeaveVehiclePerform(VehiclePassengerInfo info)
	{
		base.LeaveVehiclePerform(info);
		SetDitherEnable(info, enable: false);
		RefreshSummonedEntity(info, isEnter: false);
	}

	protected override void OnHit(FHitResult hitResult)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		base.OnHit(hitResult);
		VehicleActorComponent? actorComp = ActorComp;
		UKuroVehicleMovementComponent val = ((actorComp != null) ? ((AKuroBaseVehicle)actorComp.Actor).VehicleMovementComponent : null);
		if (val != null)
		{
			_ = val.LastMotorHitPart;
			long num = (HitBuffMap.TryGetValue(val.LastMotorHitPart, out var value) ? value : 0);
			if (num > 0)
			{
				BuffComp?.AddBuff(num, new AddBuffParam
				{
					InstigatorId = BuffComp.CreatureDataId,
					Reason = "撞击buff"
				});
				EventSystem.Instance.EmitWithTarget<EMotorPart, FHitResult>(((EntityComponent)this).Entity, EEventName.MotorOnHit, val.LastMotorHitPart, hitResult);
			}
		}
	}

	protected void SetDitherEnable(VehiclePassengerInfo info, bool enable)
	{
		if (EnableDither == enable)
		{
			return;
		}
		EnableDither = enable;
		SetDitherCollisionEnable(enable);
		if (!enable)
		{
			ResetAllPendingDitherActor();
			PendingSmallItemComponents.Clear();
			ApplySmallItemComponents();
		}
		long? num = CreatureData?.GetCreatureDataId();
		Entity? passengerEntity = info.PassengerEntity;
		long? num2 = ((passengerEntity == null) ? ((long?)null) : passengerEntity.CheckGetComponent<CreatureDataComponent>()?.GetCreatureDataId());
		if (num.HasValue && num > 0 && num2.HasValue && num2 > 0)
		{
			if (enable)
			{
				CameraModel.Instance.MainModel.DitherEntityGroups.Union(num.Value, num2.Value);
				double? num3 = ((EntityComponent)this).Entity.CheckGetComponent<VehicleActorComponent>()?.Actor?.DitherEffectController?.CurrentDitherValue;
				if (num3.HasValue)
				{
					Entity? passengerEntity2 = info.PassengerEntity;
					if (passengerEntity2 != null)
					{
						passengerEntity2.CheckGetComponent<CharacterActorComponent>()?.Actor?.SetDitherEffect((float)num3.Value, ECharacterDitherType.Fight);
					}
				}
			}
			else
			{
				CameraModel.Instance.MainModel.DitherEntityGroups?.Delete(num.Value);
				CameraModel.Instance.MainModel.DitherEntityGroups?.Delete(num2.Value);
			}
		}
		else
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("vehicleCreatureDataId", num?.ToString() ?? "null");
			buffer[1] = ("passengerCreatureDataId", num2?.ToString() ?? "null");
			instance.Error((ELogModule)246, (ELogAuthor)73, "MotorcyclePerformComponent.SetDitherEnable: 载具或乘客不存在", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	protected void SetDitherCollisionEnable(bool enable)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp?.Owner is BP_Motor_BaseVehicle_C bP_Motor_BaseVehicle_C)
		{
			ECollisionEnabled collisionEnabled = (ECollisionEnabled)(enable ? 1 : 0);
			UCapsuleComponent? capsuleForDither = bP_Motor_BaseVehicle_C.CapsuleForDither;
			if (capsuleForDither != null)
			{
				((UPrimitiveComponent)capsuleForDither).SetCollisionEnabled(collisionEnabled);
			}
			UCapsuleComponent? capsuleForDither2 = bP_Motor_BaseVehicle_C.CapsuleForDither;
			if (capsuleForDither2 != null)
			{
				((UPrimitiveComponent)capsuleForDither2).SetGenerateOverlapEvents(enable);
			}
		}
	}

	protected void InitMotorcycleDither()
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp?.Owner is BP_Motor_BaseVehicle_C { CapsuleForDither: var capsuleForDither } bP_Motor_BaseVehicle_C)
		{
			if (capsuleForDither != null)
			{
				((UPrimitiveComponent)capsuleForDither).OnComponentBeginOverlap.Add((Action<UPrimitiveComponent, AActor, UPrimitiveComponent, int, bool, FHitResult>)OnComponentBeginOverlap);
			}
			DitherCapsuleHalfHeight = bP_Motor_BaseVehicle_C.CapsuleForDither.CapsuleHalfHeight;
			DitherCapsuleRadius = bP_Motor_BaseVehicle_C.CapsuleForDither.CapsuleRadius;
			DitherDepthCurve = bP_Motor_BaseVehicle_C.深度虚化值曲线;
			DitherNpcRadius = Math.Max(20f, Math.Min(bP_Motor_BaseVehicle_C.虚化碰撞NPC半径, 200f));
			Transform tmpTrans = TmpTrans1;
			FTransformDouble val = ActorComp.ActorTransform;
			tmpTrans.FromUeTransform(ref val);
			Transform tmpTrans2 = TmpTrans2;
			val = ((USceneComponent)bP_Motor_BaseVehicle_C.CapsuleForDither).D_K2_GetComponentToWorld();
			tmpTrans2.FromUeTransform(ref val);
			Transform ditherCapsuleRelativeTrans = DitherCapsuleRelativeTrans;
			val = TmpTrans2.ToUeTransform();
			FTransformDouble val2 = TmpTrans1.ToUeTransform();
			val = val.GetRelativeTransform(ref val2);
			ditherCapsuleRelativeTrans.FromUeTransform(ref val);
			double num = (double)(DitherNpcRadius + DitherCapsuleHalfHeight) / (double)DitherCapsuleHalfHeight;
			double num2 = (double)(DitherNpcRadius + DitherCapsuleRadius) / (double)DitherCapsuleRadius;
			TmpVector1.Set((double)(float)num2, (double)(float)num2, (double)(float)num);
			((USceneComponent)bP_Motor_BaseVehicle_C.CapsuleForDither).SetWorldScale3D(TmpVector1.ToUeVectorOld());
			float num3 = DitherCapsuleHalfHeight + DitherNpcRadius + 100f;
			DitherRemoveDistSquared = Math.Max(DitherRemoveDistSquared, num3 * num3);
		}
	}

	protected void OnComponentBeginOverlap(UPrimitiveComponent? overlappedComponent, AActor? otherActor, UPrimitiveComponent? otherComp, int otherBodyIndex, bool bFromSweep, FHitResult sweepResult)
	{
		if (otherActor is TsBaseCharacter tsBaseCharacter)
		{
			Entity? entityNoBlueprint = tsBaseCharacter.GetEntityNoBlueprint();
			CreatureDataComponent creatureDataComponent = ((entityNoBlueprint != null) ? entityNoBlueprint.GetComponent<CreatureDataComponent>() : null);
			if ((creatureDataComponent != null && creatureDataComponent.IsNpc()) || (creatureDataComponent != null && creatureDataComponent.IsAnimal()))
			{
				PendingDitherActorSet.Add(tsBaseCharacter);
			}
		}
	}

	private void InitSmallItemTraceElement()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (SmallItemTraceElement == null)
		{
			SmallItemTraceElement = new UTraceCapsuleElement();
			((UTraceBaseElement)SmallItemTraceElement).bIsSingle = false;
			((UTraceBaseElement)SmallItemTraceElement).bIgnoreSelf = true;
			((UTraceBaseElement)SmallItemTraceElement).WorldContextObject = (UObject)(object)ActorComp.Owner;
			((UTraceBaseElement)SmallItemTraceElement).ActorsToIgnore.Add((AActor)(object)ActorComp.Actor);
			((UTraceBaseElement)SmallItemTraceElement).SetTraceTypeQuery(KuroTraceTypeQuery.IkGround);
			SmallItemTraceElement.Radius = DitherCapsuleRadius;
			SmallItemTraceElement.HalfHeight = DitherCapsuleHalfHeight;
		}
	}

	private void HandleSmallItemTrace()
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		if (OverlapSmallObjectEffectBuff <= 0 || !EnableDither)
		{
			return;
		}
		if ((MoveComp?.Speed ?? 0f) >= 1000f)
		{
			PendingSmallItemComponents.Clear();
			ApplySmallItemComponents();
		}
		else
		{
			if (Time.Instance.Now < NextSmallItemTraceTime)
			{
				return;
			}
			NextSmallItemTraceTime = Time.Instance.Now + 500.0;
			InitSmallItemTraceElement();
			CalculateCapsuleTransform();
			Vector location = TmpTrans2.GetLocation();
			TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)SmallItemTraceElement, (IVector)(object)location);
			TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)SmallItemTraceElement, (IVector)(object)location);
			TraceElementCommon.Instance.SetCapsuleOrientation(SmallItemTraceElement, (IRotator)(object)TmpTrans2.GetRotation().Rotator((Rotator)null));
			bool flag = TraceElementCommon.Instance.CapsuleTrace(SmallItemTraceElement, "MotorcycleSmallItemTrace");
			PendingSmallItemComponents.Clear();
			if (flag)
			{
				UKuroHitResult hitResult = ((UTraceBaseElement)SmallItemTraceElement).HitResult;
				int hitCount = hitResult.GetHitCount();
				for (int i = 0; i < hitCount; i++)
				{
					UPrimitiveComponent val = hitResult.Components.Get(i).Get();
					bool flag2 = val != null && ((UnrealObject)val).IsValid() && ((UActorComponent)val).ComponentHasTag(SmallItemTag);
					if (!flag2 && val != null && ((UnrealObject)val).IsValid() && val is UCollisionClusterComponent)
					{
						flag2 = UKuroCollisionLibrary.ActorHasTag(((UActorComponent)val).GetOwner(), ref SmallItemTag, hitResult.ItemArray.Get(i));
					}
					if (flag2 && val != null && ((UnrealUObject)val).IsA(UStaticMeshComponent.StaticClass()))
					{
						PendingSmallItemComponents.Add((UStaticMeshComponent)(object)((val is UStaticMeshComponent) ? val : null));
					}
				}
			}
			ApplySmallItemComponents();
		}
	}

	private void ApplySmallItemComponents()
	{
		foreach (UStaticMeshComponent pendingSmallItemComponent in PendingSmallItemComponents)
		{
			if (!DetectedSmallItemComponents.Contains(pendingSmallItemComponent))
			{
				SceneOpacityController.Instance.SetOpacity(pendingSmallItemComponent, ((ObjectBase)((EntityComponent)this).Entity).Id, enable: true);
			}
		}
		foreach (UStaticMeshComponent detectedSmallItemComponent in DetectedSmallItemComponents)
		{
			if (!PendingSmallItemComponents.Contains(detectedSmallItemComponent))
			{
				SceneOpacityController.Instance.SetOpacity(detectedSmallItemComponent, ((ObjectBase)((EntityComponent)this).Entity).Id, enable: false);
			}
		}
		HashSet<UStaticMeshComponent> detectedSmallItemComponents = DetectedSmallItemComponents;
		DetectedSmallItemComponents = PendingSmallItemComponents;
		PendingSmallItemComponents = detectedSmallItemComponents;
	}

	protected void HandlePendingDitherActor()
	{
		if (PendingDitherActorSet.Count <= 0)
		{
			return;
		}
		CalculateCapsuleTransform();
		List<TsBaseCharacter> list = new List<TsBaseCharacter>();
		foreach (TsBaseCharacter item in PendingDitherActorSet)
		{
			if (!((UnrealObject)item).IsValid())
			{
				list.Add(item);
				continue;
			}
			Entity entityNoBlueprint = item.GetEntityNoBlueprint();
			BaseCharacterComponent baseCharacterComponent = ((entityNoBlueprint != null) ? entityNoBlueprint.GetComponent<BaseCharacterComponent>() : null);
			if (baseCharacterComponent == null || !((EntityComponent)baseCharacterComponent).Valid)
			{
				list.Add(item);
			}
			else if (((ObjectBase)(entityNoBlueprint.GetComponent<CharacterDriveVehicleComponent>()?.VehicleEntity?)).Id == ((ObjectBase)((EntityComponent)this).Entity).Id)
			{
				list.Add(item);
				item.SetDitherEffect(1f, ECharacterDitherType.Fight);
			}
			else if (Vector.DistSquared(baseCharacterComponent.ActorLocationProxy, ActorComp.ActorLocationProxy) > (double)DitherRemoveDistSquared)
			{
				list.Add(item);
				item.SetDitherEffect(1f, ECharacterDitherType.Fight);
			}
			else
			{
				double num = CalcDitherValue(baseCharacterComponent);
				item.SetDitherEffect((float)num, ECharacterDitherType.Fight);
			}
		}
		foreach (TsBaseCharacter item2 in list)
		{
			PendingDitherActorSet.Remove(item2);
		}
	}

	protected double CalcDitherValue(BaseCharacterComponent otherActorComp)
	{
		double val = GetMinDistFromPointToCapsule(otherActorComp.ActorLocationProxy) - (double)DitherCapsuleRadius;
		double num = MathUtils.Instance.Clamp(Math.Max(0.0, val) / (double)DitherNpcRadius, 0.0, 1.0);
		if (DitherDepthCurve != null)
		{
			return MathUtils.Instance.Clamp(DitherDepthCurve.GetFloatValue((float)num), 0f, 1f);
		}
		return num;
	}

	protected void ResetAllPendingDitherActor()
	{
		foreach (TsBaseCharacter item in PendingDitherActorSet)
		{
			if (((UnrealObject)item).IsValid())
			{
				Entity? entityNoBlueprint = item.GetEntityNoBlueprint();
				BaseCharacterComponent obj = ((entityNoBlueprint != null) ? entityNoBlueprint.GetComponent<BaseCharacterComponent>() : null);
				if (obj != null && ((EntityComponent)obj).Valid)
				{
					item.SetDitherEffect(1f, ECharacterDitherType.Fight);
				}
			}
		}
		PendingDitherActorSet.Clear();
	}

	protected void CalculateCapsuleTransform()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		Transform tmpTrans = TmpTrans1;
		FTransformDouble actorTransform = ActorComp.ActorTransform;
		tmpTrans.FromUeTransform(ref actorTransform);
		DitherCapsuleRelativeTrans.ComposeTransforms(TmpTrans1, TmpTrans2);
		TmpVector2.DeepCopy(TmpTrans2.GetLocation());
		TmpTrans2.GetRotation().GetUpVector(TmpVector3);
		TmpVector3.MultiplyEqual((double)(DitherCapsuleHalfHeight - DitherCapsuleRadius));
		TmpVector2.Addition(TmpVector3, CapsulePointA);
		TmpVector2.Subtraction(TmpVector3, CapsulePointB);
		TryDebugDraw();
		GravityUtils.Instance.ConvertToPlanarVectorForActor(ActorComp, CapsulePointA);
		GravityUtils.Instance.ConvertToPlanarVectorForActor(ActorComp, CapsulePointB);
	}

	protected double GetMinDistFromPointToCapsule(Vector otherLocation)
	{
		TmpVector1.DeepCopy(otherLocation);
		GravityUtils.Instance.ConvertToPlanarVectorForActor(ActorComp, TmpVector1);
		if (CapsulePointA.Equals(CapsulePointB, 9.999999747378752E-05))
		{
			return Vector.Dist(TmpVector1, CapsulePointA);
		}
		CapsulePointB.Subtraction(CapsulePointA, TmpVector3);
		TmpVector1.Subtraction(CapsulePointA, TmpVector5);
		double num = Vector.DotProduct(TmpVector3, TmpVector5) / TmpVector3.SizeSquared();
		if (num > 0.0 && num < 1.0)
		{
			TmpVector3.MultiplyEqual(num);
			TmpVector3.SubtractionEqual(TmpVector5);
			return TmpVector3.Size();
		}
		if (!(num <= 0.0))
		{
			return Vector.Dist(TmpVector1, CapsulePointB);
		}
		return Vector.Dist(TmpVector1, CapsulePointA);
	}

	protected void TryDebugDraw()
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		if (DitherDebugMode)
		{
			double num = (double)(DitherNpcRadius + DitherCapsuleHalfHeight) / (double)DitherCapsuleHalfHeight;
			double num2 = (double)(DitherNpcRadius + DitherCapsuleRadius) / (double)DitherCapsuleRadius;
			CapsulePointA.Addition(CapsulePointB, MathUtils.Instance.CommonTempVector);
			MathUtils.Instance.CommonTempVector.MultiplyEqual(0.5);
			UKismetSystemLibrary.D_DrawDebugCapsule((UObject)(object)ActorComp?.Actor, MathUtils.Instance.CommonTempVector.ToUeVector(false), DitherCapsuleHalfHeight, DitherCapsuleRadius, TmpTrans2.GetRotation().Rotator((Rotator)null).ToUeRotator(), (Nullable)new FLinearColor(1f, 0f, 0f, 1f), 0f, 5f);
			UKismetSystemLibrary.D_DrawDebugCapsule((UObject)(object)ActorComp?.Actor, MathUtils.Instance.CommonTempVector.ToUeVector(false), (float)((double)DitherCapsuleHalfHeight * num), (float)((double)DitherCapsuleRadius * num2), TmpTrans2.GetRotation().Rotator((Rotator)null).ToUeRotator(), (Nullable)new FLinearColor(0f, 1f, 0f, 1f), 0f, 5f);
		}
	}

	protected override void OnAddTrialAttributeModifier(VehiclePassengerInfo info)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		Nullable trialMotorConfig = MotorConfig.Instance.GetTrialMotorConfig(TrialAttributeId.Value);
		if (!trialMotorConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)246, (ELogAuthor)86, "无效的试用属性", new ReadOnlySpan<(string, object)>(("Id", (object)TrialAttributeId)));
			return;
		}
		TrialMotor value = trialMotorConfig.Value;
		if (value.TechTreeType == 1)
		{
			((EntityComponent)this).Entity.GetComponent<MotorcycleFreezeWaterComponent>()?.SetIsFunctionOpenOverride(true);
			((EntityComponent)this).Entity.GetComponent<MotorcycleMoveComponent>()?.SetIsFunctionOpenOverride(true);
			BaseTagComponent component = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
			component?.AddTag(GameplayTagDefine.EGameplayTagId["载具.摩托.科技树.战斗相关.科技树3节点8"]);
			component?.AddTag(GameplayTagDefine.EGameplayTagId["载具.摩托.科技树.战斗相关.科技树3节点7"]);
		}
		value = trialMotorConfig.Value;
		if (value.Level != 0)
		{
			MotorConfig instance = MotorConfig.Instance;
			value = trialMotorConfig.Value;
			Nullable motorLevelConfig = instance.GetMotorLevelConfig(value.Level);
			if (!motorLevelConfig.HasValue)
			{
				Log instance2 = Log.Instance;
				value = trialMotorConfig.Value;
				(string, object) reference = ("Level", value.Level);
				instance2.Error((ELogModule)246, (ELogAuthor)86, "无效的等级", new ReadOnlySpan<(string, object)>(in reference));
			}
			else
			{
				Log.Instance.Info((ELogModule)246, (ELogAuthor)86, "添加试用属性Modifier", new ReadOnlySpan<(string, object)>(("Level", (object)TrialAttributeId)));
				FormationAttributeController instance3 = FormationAttributeController.Instance;
				string modifierKey = ModifierKey;
				MotorLvl value2 = motorLevelConfig.Value;
				instance3.AddSpeedModifier(modifierKey, EFormationAttributeId.MotorcycleStrength, EModifierType.Override, value2.NitrogenRecoverRate, 1);
			}
		}
	}

	protected override void OnRemoveTrialAttributeModifier(VehiclePassengerInfo info)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Nullable trialMotorConfig = MotorConfig.Instance.GetTrialMotorConfig(TrialAttributeId.Value);
		if (trialMotorConfig.HasValue)
		{
			TrialMotor valueOrDefault = trialMotorConfig.GetValueOrDefault();
			if (valueOrDefault.TechTreeType == 1)
			{
				((EntityComponent)this).Entity.GetComponent<MotorcycleFreezeWaterComponent>()?.SetIsFunctionOpenOverride(null);
				((EntityComponent)this).Entity.GetComponent<MotorcycleMoveComponent>()?.SetIsFunctionOpenOverride(null);
				BaseTagComponent component = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
				component?.RemoveTag(GameplayTagDefine.EGameplayTagId["载具.摩托.科技树.战斗相关.科技树3节点8"]);
				component?.RemoveTag(GameplayTagDefine.EGameplayTagId["载具.摩托.科技树.战斗相关.科技树3节点7"]);
			}
		}
		Log.Instance.Info((ELogModule)246, (ELogAuthor)86, "移除试用属性Modifier", new ReadOnlySpan<(string, object)>(("Id", (object)TrialAttributeId)));
		FormationAttributeController.Instance.RemoveSpeedModifier(ModifierKey, EFormationAttributeId.MotorcycleStrength);
	}

	public override void FixBornLocation(Vector? target = null, string? context = null)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		base.FixBornLocation();
		ActorComp?.SetActorLocation(target.ToUeVector(false), context, sweep: false);
	}

	public override bool TryEnter(Entity entity, int seat)
	{
		bool flag = base.TryEnter(entity, seat);
		if (flag && ((ObjectBase)entity).Id == Global.BaseCharacter?.GetEntityIdNoBlueprint())
		{
			SendGetOnLogEvent(entity);
		}
		return flag;
	}

	public override int TryEnterAtOnce(Entity entity, int seat, string reason = "", bool notSync = false)
	{
		int num = base.TryEnterAtOnce(entity, seat, reason, notSync);
		if (num > 0 && ((ObjectBase)entity).Id == Global.BaseCharacter?.GetEntityIdNoBlueprint())
		{
			SendGetOnLogEvent(entity);
		}
		return num;
	}

	protected void SendGetOnLogEvent(Entity entity)
	{
		BaseActorComponent component = entity.GetComponent<BaseActorComponent>();
		if (component != null)
		{
			MotorSummonGetOnLogEvent motorSummonGetOnLogEvent = new MotorSummonGetOnLogEvent();
			motorSummonGetOnLogEvent.pos_x = (float)component.ActorLocationProxy.X;
			motorSummonGetOnLogEvent.pos_y = (float)component.ActorLocationProxy.Y;
			motorSummonGetOnLogEvent.pos_z = (float)component.ActorLocationProxy.Z;
			motorSummonGetOnLogEvent.operation_type = 2;
			LogReportController.Instance.LogReport(motorSummonGetOnLogEvent);
		}
	}

	public static void CreateStaticDefaultValue()
	{
		DitherDebugMode = false;
	}

	public static void ResetStaticDefaultValue()
	{
		DitherDebugMode = false;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		MotorcyclePerformComponent motorcyclePerformComponent = (MotorcyclePerformComponent)(object)componentTemplate;
		if (motorcyclePerformComponent.BuffComp == null)
		{
			BuffComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BuffComp), "BuffComp"))
		{
			return false;
		}
		SetNoDriverFrame = motorcyclePerformComponent.SetNoDriverFrame;
		if (motorcyclePerformComponent.DrivingBuffs != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DrivingBuffs), "DrivingBuffs"))
		{
			return false;
		}
		DrivingBuffActivatingInternal = motorcyclePerformComponent.DrivingBuffActivatingInternal;
		if (motorcyclePerformComponent.HitBuffMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)HitBuffMap), "HitBuffMap"))
		{
			return false;
		}
		if (motorcyclePerformComponent.DayTimeBuffs != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DayTimeBuffs), "DayTimeBuffs"))
		{
			return false;
		}
		OverlapSmallObjectEffectBuff = motorcyclePerformComponent.OverlapSmallObjectEffectBuff;
		if (motorcyclePerformComponent.DetectedSmallItemComponents == null)
		{
			DetectedSmallItemComponents = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<UStaticMeshComponent>(DetectedSmallItemComponents), "DetectedSmallItemComponents"))
		{
			return false;
		}
		if (motorcyclePerformComponent.PendingSmallItemComponents == null)
		{
			PendingSmallItemComponents = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<UStaticMeshComponent>(PendingSmallItemComponents), "PendingSmallItemComponents"))
		{
			return false;
		}
		if (motorcyclePerformComponent.SmallItemTraceElement == null)
		{
			SmallItemTraceElement = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SmallItemTraceElement), "SmallItemTraceElement"))
		{
			return false;
		}
		NextSmallItemTraceTime = motorcyclePerformComponent.NextSmallItemTraceTime;
		HourInternal = motorcyclePerformComponent.HourInternal;
		CurrentHourEffectInternal = motorcyclePerformComponent.CurrentHourEffectInternal;
		LaunchSpeedFadeTimeInternal = motorcyclePerformComponent.LaunchSpeedFadeTimeInternal;
		LaunchVehicleSpeedAddRatioInternal = motorcyclePerformComponent.LaunchVehicleSpeedAddRatioInternal;
		if (motorcyclePerformComponent.LaunchSpeedFadeCurveInternal == null)
		{
			LaunchSpeedFadeCurveInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LaunchSpeedFadeCurveInternal), "LaunchSpeedFadeCurveInternal"))
		{
			return false;
		}
		NextResetSeatTransTime = motorcyclePerformComponent.NextResetSeatTransTime;
		DitherNpcRadius = motorcyclePerformComponent.DitherNpcRadius;
		if (motorcyclePerformComponent.DitherDepthCurve == null)
		{
			DitherDepthCurve = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DitherDepthCurve), "DitherDepthCurve"))
		{
			return false;
		}
		DitherCapsuleHalfHeight = motorcyclePerformComponent.DitherCapsuleHalfHeight;
		DitherCapsuleRadius = motorcyclePerformComponent.DitherCapsuleRadius;
		if (motorcyclePerformComponent.DitherCapsuleRelativeTrans == null)
		{
			DitherCapsuleRelativeTrans = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DitherCapsuleRelativeTrans), "DitherCapsuleRelativeTrans"))
		{
			return false;
		}
		if (motorcyclePerformComponent.CapsulePointA == null)
		{
			CapsulePointA = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CapsulePointA), "CapsulePointA"))
		{
			return false;
		}
		if (motorcyclePerformComponent.CapsulePointB == null)
		{
			CapsulePointB = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CapsulePointB), "CapsulePointB"))
		{
			return false;
		}
		DitherRemoveDistSquared = motorcyclePerformComponent.DitherRemoveDistSquared;
		if (motorcyclePerformComponent.PendingDitherActorSet == null)
		{
			PendingDitherActorSet = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<TsBaseCharacter>(PendingDitherActorSet), "PendingDitherActorSet"))
		{
			return false;
		}
		EnableDither = motorcyclePerformComponent.EnableDither;
		return true;
	}
}
