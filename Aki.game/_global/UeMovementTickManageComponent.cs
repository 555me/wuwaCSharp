using System;
using System.Collections.Generic;
using CSharpScript.Game.NewWorld.Pawn.Component;
using UnrealEngine;

public class UeMovementTickManageComponent : EntityComponent, IUeMovementComp
{
	private CharacterActorComponent? ActorComp;

	private UCharacterMovementComponent? MoveComponent;

	private CharacterAnimationComponent? AnimComp;

	private BaseVehiclePerformComponent? VehiclePerformComp;

	private BaseMoveComponent? CharacterMoveComp;

	private ActorDebugMovementComponent? DebugComp;

	private bool FixFacingForVelocity;

	private float FixFacingTurnSpeed;

	private int ProxyTickCount;

	private float ProxyTickDelta;

	private EMovementTickMode TickModeInternal;

	private bool HasMove;

	private float ModelBufferTimeLength;

	private Nullable OldMeshTransform;

	private readonly Vector OldActorLocation = Vector.Create();

	private readonly Rotator OldActorRotator = Rotator.Create();

	private bool ForbiddenTickPoseInternal;

	private FAnimUpdateRateParameters? UroParams;

	private bool TeleportLockInternal;

	public bool Frozen;

	private long DebugLastTickFrame;

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Rotator TmpRotator = Rotator.Create();

	[StaticVariableRuleIgnore]
	private static readonly Quat TmpFacingQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	public bool EnableVelocityInfoCache;

	public List<VelocityCacheInfo> VelocityInfoCacheArray = new List<VelocityCacheInfo>();

	public int VelocityInfoFrameSize = 5;

	public int FrameCounter;

	public long LastFrame;

	public Vector TmpVectorField = Vector.Create();

	public override Type[] Dependencies => new Type[1] { typeof(CharacterActorComponent) };

	public UeSkeletalTickManageComponent? SkelTickMgr { get; set; }

	public EMovementTickMode TickMode
	{
		get
		{
			return TickModeInternal;
		}
		protected set
		{
			if (TickModeInternal == value)
			{
				return;
			}
			EMovementTickMode tickModeInternal = TickModeInternal;
			TickModeInternal = value;
			switch (tickModeInternal)
			{
			case EMovementTickMode.TsProxy:
				UeMovementTickController.DeleteManager(this, 0);
				TickSystem.Instance.CleanMovementProxyTickFunction(MoveComponent);
				if (value != EMovementTickMode.TsProxyNotParallel)
				{
					ProxyTickCount = 0;
					ProxyTickDelta = 0f;
				}
				break;
			case EMovementTickMode.UeUpdate:
				((UActorComponent)MoveComponent).SetKuroOnlyTickOutside(true);
				((UActorComponent)MoveComponent).SetComponentTickEnabled(false);
				break;
			case EMovementTickMode.TsProxyNotParallel:
				UeMovementTickController.DeleteManager(this, 0);
				break;
			}
			switch (value)
			{
			case EMovementTickMode.TsProxy:
				UeMovementTickController.AddManager(this, 0);
				TickSystem.Instance.SetMovementProxyTickFunction((ETickingGroup)0, MoveComponent, 1);
				break;
			case EMovementTickMode.UeUpdate:
				((UActorComponent)MoveComponent).SetKuroOnlyTickOutside(false);
				((UActorComponent)MoveComponent).SetComponentTickEnabled(true);
				break;
			case EMovementTickMode.TsProxyNotParallel:
				UeMovementTickController.AddManager(this, 0);
				break;
			case EMovementTickMode.TsTakeOver:
				break;
			}
		}
	}

	protected bool ForbiddenTickPose
	{
		get
		{
			return ForbiddenTickPoseInternal;
		}
		set
		{
			if (ForbiddenTickPoseInternal != value)
			{
				ForbiddenTickPoseInternal = value;
				MoveComponent.bForbiddenTickPose = value;
			}
		}
	}

	public bool TeleportLock
	{
		get
		{
			return TeleportLockInternal;
		}
		set
		{
			if (TeleportLockInternal != value)
			{
				TeleportLockInternal = value;
				ActorComp.SetActorVelocity(Vector.ZeroVectorProxy);
			}
		}
	}

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedTickInternal => true;

	public override bool NeedEntityBudgetTickEnableChangeInternal => true;

	protected override bool OnStart()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Expected Obj, but got Unknown
		ActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		CharacterMoveComp = ((EntityComponent)this).Entity.GetComponent<BaseMoveComponent>();
		VehiclePerformComp = ((EntityComponent)this).Entity.GetComponent<BaseVehiclePerformComponent>();
		UActorComponent componentByClass = ActorComp.Owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UCharacterMovementComponent.StaticClass()));
		MoveComponent = (UCharacterMovementComponent?)(object)((componentByClass is UCharacterMovementComponent) ? componentByClass : null);
		if (MoveComponent == null)
		{
			return false;
		}
		DebugComp = ((EntityComponent)this).Entity.GetComponent<ActorDebugMovementComponent>();
		SkelTickMgr = ((EntityComponent)this).Entity.GetComponent<UeSkeletalTickManageComponent>();
		((UActorComponent)MoveComponent).SetKuroOnlyTickOutside(true);
		((UActorComponent)MoveComponent).SetComponentTickEnabled(false);
		AnimComp = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>();
		ForbiddenTickPose = ((EntityComponent)this).Entity.GetTickInterval() > 1 || UeSkeletalTickController.EnabledNewSkelTickTiming;
		DebugLastTickFrame = Time.Instance.Frame;
		TeleportLockInternal = false;
		TickMode = (UeMovementTickController.EnabledMovementParallel ? EMovementTickMode.TsProxy : EMovementTickMode.TsTakeOver);
		if (SundryModel.Instance.RoleFallingDebugLogOn && ActorComp.IsRoleAndCtrlByMe)
		{
			SetVelocityInfoCacheEnable(enable: true);
		}
		UroParams = new FAnimUpdateRateParameters();
		return true;
	}

	protected override bool OnEnd()
	{
		TickMode = EMovementTickMode.None;
		OldMeshTransform = null;
		return true;
	}

	protected override void OnDisable(string reason)
	{
		if (ActorComp?.Actor != null)
		{
			((ACharacter)ActorComp.Actor).BasedMovement.MovementBase = null;
		}
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null && actorComp.IsRoleAndCtrlByMe)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Entity", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer[1] = ("DisableInfo", ((EntityComponent)this).DumpDisableInfo());
			instance.Info((ELogModule)85, (ELogAuthor)6, "UeMovementTickManageComponent Disable", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	protected override void OnEnable()
	{
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null && actorComp.IsRoleAndCtrlByMe)
		{
			Log.Instance.Info((ELogModule)85, (ELogAuthor)6, "UeMovementTickManageComponent Enable", new ReadOnlySpan<(string, object)>(("Entity", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
		}
		DebugLastTickFrame = Time.Instance.Frame;
		AnimComp?.ConsumeRootMotion();
	}

	protected override void OnTick(float delta)
	{
		if (TickMode != EMovementTickMode.TsTakeOver)
		{
			return;
		}
		TickMovement(delta);
		ResetCachedTransformAndSetModelBuffer();
		if (!UeMovementTickController.EnabledMovementParallel)
		{
			return;
		}
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null)
		{
			AActor attachRootParentActor = ((AActor)actorComp.Actor).GetAttachRootParentActor();
			if (((attachRootParentActor != null) ? new bool?(((UnrealObject)attachRootParentActor).IsValid()) : ((bool?)null)) == true)
			{
				TickMode = EMovementTickMode.TsProxyNotParallel;
				return;
			}
		}
		TickMode = EMovementTickMode.TsProxy;
	}

	public bool CanTickDefault()
	{
		return ((EntityComponent)this).Active;
	}

	public bool CanTickWithDistance()
	{
		if (CharacterMoveComp != null)
		{
			if (((EntityComponent)this).Active)
			{
				return CharacterMoveComp.CanMoveWithDistance();
			}
			return false;
		}
		return ((EntityComponent)this).Active;
	}

	public void PreProxyTick(float delta)
	{
		ProxyTickCount++;
		ProxyTickDelta += ((EntityComponent)this).Entity.TimeDilation * delta;
		if (ProxyTickCount >= ((EntityComponent)this).Entity.GetTickInterval())
		{
			TickMovement(ProxyTickDelta);
		}
	}

	public void ProxyTick()
	{
		if (ProxyTickCount >= ((EntityComponent)this).Entity.GetTickInterval())
		{
			ResetCachedTransformAndSetModelBuffer();
			ProxyTickCount = 0;
			ProxyTickDelta = 0f;
		}
		if (!UeMovementTickController.EnabledMovementParallel)
		{
			TickMode = EMovementTickMode.TsTakeOver;
			return;
		}
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null)
		{
			AActor attachRootParentActor = ((AActor)actorComp.Actor).GetAttachRootParentActor();
			if (((attachRootParentActor != null) ? new bool?(((UnrealObject)attachRootParentActor).IsValid()) : ((bool?)null)) == true)
			{
				TickMode = EMovementTickMode.TsProxyNotParallel;
				return;
			}
		}
		TickMode = EMovementTickMode.TsProxy;
	}

	protected void TickMovement(float delta)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_046f: Unknown result type (might be due to invalid IL or missing references)
		HasMove = false;
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null)
		{
			actorComp.LastActorLocation.DeepCopy(ActorComp.ActorLocationProxy);
		}
		CharacterActorComponent? actorComp2 = ActorComp;
		if (actorComp2 != null)
		{
			actorComp2.LastActorRotation.DeepCopy(ActorComp.ActorRotationProxy);
		}
		CheckTickFrame();
		if (MoveComponent == null || TeleportLock || (WorldController.Instance.GetIsWorldOriginInUiMode() && MoveComponent.MovementMode != TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)3)))
		{
			return;
		}
		CharacterActorComponent? actorComp3 = ActorComp;
		if (((actorComp3 != null) ? ((AActor)actorComp3.Actor).GetAttachRootParentActor() : null) != null)
		{
			BaseMoveComponent? characterMoveComp = CharacterMoveComp;
			if (characterMoveComp == null || !characterMoveComp.NeedRootMotionWhenAttached)
			{
				return;
			}
		}
		if (DebugComp != null)
		{
			DebugComp.MarkDebugRecord("移动组件更新前 ", null, noInspection: true);
		}
		if (VehiclePerformComp != null)
		{
			foreach (VehiclePassengerInfo value in VehiclePerformComp.PassengerInfoMap.Values)
			{
				Entity? passengerEntity = value.PassengerEntity;
				((passengerEntity != null) ? passengerEntity.GetComponent<ActorDebugMovementComponent>() : null)?.MarkDebugRecord("载具移动组件更新前", null, noInspection: true);
			}
		}
		CharacterMoveComp.ConsumeForceFallingSpeed();
		float num = ((EntityComponent)this).Entity.GetComponent<PawnTimeScaleComponent>()?.CurrentTimeScale ?? 1f;
		BaseMoveComponent? characterMoveComp2 = CharacterMoveComp;
		if (characterMoveComp2 == null || !characterMoveComp2.NeedRootMotionWhenAttached)
		{
			BaseMoveComponent? characterMoveComp3 = CharacterMoveComp;
			if (characterMoveComp3 != null && characterMoveComp3.IsSpecialMove)
			{
				goto IL_04c9;
			}
		}
		if (CharacterMoveComp != null)
		{
			CharacterMoveComp.GetAndConsumeAddMove(delta * 0.001f * num, TmpVector, TmpRotator);
			FVectorDouble val = TmpVector.ToUeVector(false);
			FQuat val3;
			if (!TmpRotator.IsNearlyZero())
			{
				FRotator val2 = TmpRotator.ToUeRotator();
				val3 = val2.Quaternion();
			}
			else
			{
				val3 = FQuat.Identity;
			}
			FQuat val4 = val3;
			if (UeTickManageDefine.EnabledFacingUpdateOnAddMove && CharacterMoveComp is CharacterMoveComponent characterMoveComponent)
			{
				characterMoveComponent.GetUpdateFacingOffset(delta * 0.001f * num, TmpFacingQuat);
				FQuat val5 = TmpFacingQuat.ToUeQuat();
				val4 = (ref val5) * (ref val4);
			}
			if (!val.IsNearlyZero(9.999999747378752E-05))
			{
				if (MoveComponent.MovementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)3))
				{
					ActorComp.AddActorWorldOffset(val, "AddMove");
				}
				else
				{
					MoveComponent.SetAddMove(val);
				}
			}
			if (!val4.IsIdentity(1E-08f))
			{
				FQuat actorQuat = ActorComp.ActorQuat;
				FQuat val5 = (ref actorQuat) * (ref val4);
				FQuat val6 = actorQuat.Inverse();
				FQuat addRotation = (ref val5) * (ref val6);
				if (!addRotation.IsIdentity(1E-08f))
				{
					MoveComponent.SetAddRotation(addRotation);
				}
			}
		}
		bool flag = ((EntityComponent)this).Entity.GetTickInterval() > 1;
		ForbiddenTickPose = flag || Frozen || UeSkeletalTickController.EnabledNewSkelTickTiming;
		ModelBufferTimeLength = 0f;
		CharacterAnimationComponent? animComp = AnimComp;
		object obj;
		if (animComp == null)
		{
			obj = null;
		}
		else
		{
			TsBaseCharacter? actor = animComp.Actor;
			obj = ((actor != null) ? ((ACharacter)actor).Mesh : null);
		}
		USkeletalMeshComponent val7 = (USkeletalMeshComponent)obj;
		if (val7 != null && ((USkinnedMeshComponent)val7).bEnableUpdateRateOptimizations)
		{
			CharacterAnimationComponent? animComp2 = AnimComp;
			if (animComp2 != null)
			{
				UAnimInstance? mainAnimInstance = animComp2.MainAnimInstance;
				if (((mainAnimInstance != null) ? new bool?(mainAnimInstance.HasKuroRootMotionAnim()) : ((bool?)null)) == true && CharacterMoveComp?.BasePlatform == null)
				{
					((USkinnedMeshComponent)val7).GetAnimUpdateRateParameters(ref UroParams);
					if (!UroParams.bSkipUpdate && UroParams.UpdateRate > ((EntityComponent)this).Entity.GetTickInterval())
					{
						ModelBufferTimeLength = (float)UroParams.UpdateRate * delta * CharacterModel.Instance.InverseSelfCenteredTimeDilation / (float)Math.Max(1, ((EntityComponent)this).Entity.GetTickInterval());
					}
				}
			}
		}
		if (flag)
		{
			CharacterAnimationComponent? animComp3 = AnimComp;
			if (animComp3 != null && ((EntityComponent)animComp3).Valid && ActorComp.Owner.WasRecentlyRenderedOnScreen(0.2f))
			{
				ModelBufferTimeLength = Math.Max(delta * CharacterModel.Instance.InverseSelfCenteredTimeDilation, ModelBufferTimeLength);
			}
		}
		if (ModelBufferTimeLength <= 10f || AnimComp == null)
		{
			((UActorComponent)MoveComponent).KuroTickComponentOutside(delta * 0.001f * num);
		}
		else
		{
			OldMeshTransform = AnimComp.GetMeshTransform();
			OldActorLocation.DeepCopy(ActorComp.ActorLocationProxy);
			OldActorRotator.DeepCopy(ActorComp.ActorRotationProxy);
			((UActorComponent)MoveComponent).KuroTickComponentOutside(delta * 0.001f * num);
			ActorComp.ResetAllCachedTime();
		}
		goto IL_04c9;
		IL_04c9:
		HasMove = true;
	}

	protected void ResetCachedTransformAndSetModelBuffer()
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		CacheVelocityInfo("AfterTickMovement");
		UpdateVelocityCache();
		if (!HasMove)
		{
			return;
		}
		BaseMoveComponent? characterMoveComp = CharacterMoveComp;
		if (characterMoveComp == null || !characterMoveComp.IsSpecialMove)
		{
			ActorComp.ResetAllCachedTime();
		}
		if (OldMeshTransform.HasValue && ModelBufferTimeLength >= 10f && (!OldActorLocation.Equals(ActorComp.ActorLocationProxy, 9.999999747378752E-05) || !OldActorRotator.Equals(ActorComp.ActorRotationProxy, 0.0001f)))
		{
			AnimComp.SetModelBuffer(OldMeshTransform.Value, ModelBufferTimeLength);
			OldMeshTransform = null;
		}
		CharacterMoveComp.ApplyForceSpeedAndRecordSpeed();
		if (DebugComp != null)
		{
			DebugComp.MarkDebugRecord("移动组件更新后", null, noInspection: true);
		}
		if (VehiclePerformComp != null)
		{
			foreach (VehiclePassengerInfo value in VehiclePerformComp.PassengerInfoMap.Values)
			{
				Entity? passengerEntity = value.PassengerEntity;
				ActorDebugMovementComponent actorDebugMovementComponent = ((passengerEntity != null) ? passengerEntity.GetComponent<ActorDebugMovementComponent>() : null);
				Entity? passengerEntity2 = value.PassengerEntity;
				((passengerEntity2 != null) ? passengerEntity2.GetComponent<BaseActorComponent>() : null)?.ResetAllCachedTime();
				actorDebugMovementComponent?.MarkDebugRecord("载具移动组件更新后", null, noInspection: true);
			}
		}
		if (FixFacingForVelocity)
		{
			FixFacingForVelocity = false;
			MathUtils.Instance.CommonTempVector.DeepCopy(ActorComp.ActorVelocityProxy);
			if (MathUtils.Instance.CommonTempVector.Normalize(9.99999993922529E-09))
			{
				ActorComp.SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)MathUtils.Instance.CommonTempVector), clearGravityDirect: true);
				ActorComp.SetOverrideTurnSpeed(FixFacingTurnSpeed);
			}
		}
	}

	private void CheckTickFrame()
	{
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null && actorComp.IsRoleAndCtrlByMe && Time.Instance.Frame - DebugLastTickFrame > 1)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("DebugLastTickFrame", DebugLastTickFrame);
			buffer[1] = ("Current", Time.Instance.Frame);
			instance.Warn((ELogModule)85, (ELogAuthor)6, "[b1057126] 角色更新异常", (ReadOnlySpan<(string, object)>)buffer);
		}
		DebugLastTickFrame = Time.Instance.Frame;
	}

	public override void OnEntityBudgetTickEnableChange(bool isEnable)
	{
		CharacterAnimationComponent? animComp = AnimComp;
		if ((animComp != null && ((EntityComponent)animComp).Valid) & isEnable)
		{
			AnimComp.ConsumeRootMotion();
		}
	}

	public void EnableFixFacingForVelocityOneFrame(bool enable, float? turnSpeed)
	{
		if (FixFacingForVelocity != enable)
		{
			FixFacingForVelocity = enable;
			FixFacingTurnSpeed = turnSpeed ?? ActorComp?.OverrideTurnSpeed ?? 180f;
		}
	}

	public void SetVelocityInfoCacheEnable(bool enable)
	{
		if (EnableVelocityInfoCache != enable)
		{
			((ACharacter)ActorComp.Actor).CharacterMovement.bKuroVelocityDebug = enable;
			((ACharacter)ActorComp.Actor).Mesh.bRootMotionDebug = enable;
			EnableVelocityInfoCache = enable;
			VelocityInfoCacheArray.Clear();
			FrameCounter = 0;
		}
	}

	public void UpdateVelocityCache()
	{
		if (!EnableVelocityInfoCache)
		{
			return;
		}
		while (FrameCounter > VelocityInfoFrameSize)
		{
			long? num = null;
			if (VelocityInfoCacheArray.Count > 0)
			{
				num = VelocityInfoCacheArray[0]?.Frame;
				VelocityInfoCacheArray.RemoveAt(0);
			}
			while (VelocityInfoCacheArray.Count != 0 && num != LastFrame && num == VelocityInfoCacheArray[0].Frame)
			{
				VelocityInfoCacheArray.RemoveAt(0);
			}
			FrameCounter--;
		}
	}

	public void CacheVelocityInfo(string context)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		if (EnableVelocityInfoCache)
		{
			VelocityCacheInfo velocityCacheInfo = new VelocityCacheInfo();
			velocityCacheInfo.Frame = UKismetSystemLibrary.GetFrameCount();
			velocityCacheInfo.SpeedZ = (float)GravityUtils.Instance.GetZnInGravityForActor(ActorComp, ActorComp.ActorVelocityProxy);
			velocityCacheInfo.MoveMode = TEnumAsByte<EMovementMode>.op_Implicit(((ACharacter)ActorComp.Actor).CharacterMovement.MovementMode);
			Vector tmpVectorField = TmpVectorField;
			FVector velocity = ((UMovementComponent)((ACharacter)ActorComp.Actor).CharacterMovement).Velocity;
			tmpVectorField.FromUeVector(ref velocity);
			velocityCacheInfo.VelocityZ = (float)GravityUtils.Instance.GetZnInGravityForActor(ActorComp, TmpVectorField);
			Vector tmpVectorField2 = TmpVectorField;
			velocity = ((ACharacter)ActorComp.Actor).CharacterMovement.GetLastUpdateVelocity();
			tmpVectorField2.FromUeVector(ref velocity);
			velocityCacheInfo.LastZ = (float)GravityUtils.Instance.GetZnInGravityForActor(ActorComp, TmpVectorField);
			velocityCacheInfo.Context = context;
			long frameCount = UKismetSystemLibrary.GetFrameCount();
			VelocityInfoCacheArray.Add(velocityCacheInfo);
			FrameCounter += ((LastFrame != frameCount) ? 1 : 0);
			LastFrame = frameCount;
		}
	}

	public void DumpVelocityCacheInfo(string reason = "", bool onlyLast = false)
	{
		if (!EnableVelocityInfoCache)
		{
			return;
		}
		if (VelocityInfoCacheArray.Count == 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", ActorComp?.CreatureData.GetPbDataId());
			buffer[1] = ("Frame", UKismetSystemLibrary.GetFrameCount());
			ref(string, object) reference = ref buffer[2];
			CharacterActorComponent? actorComp = ActorComp;
			object item;
			if (actorComp == null)
			{
				item = null;
			}
			else
			{
				TsBaseCharacter actor = actorComp.Actor;
				item = ((actor != null) ? ((UnrealUObject)actor).GetName() : null);
			}
			reference = ("Name", item);
			buffer[3] = ("Reason", reason);
			instance.Info((ELogModule)86, (ELogAuthor)51, "[b1123700] Cannot dump velocity infos for empty cache", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray6<(string, object)> buffer2 = default;
		buffer2[0] = ("PbDataId", ActorComp?.CreatureData.GetPbDataId());
		buffer2[1] = ("Frame", UKismetSystemLibrary.GetFrameCount());
		buffer2[2] = ("Name", ActorComp?.Actor);
		buffer2[3] = ("Size", VelocityInfoCacheArray.Count);
		buffer2[4] = ("OnlyLast", onlyLast);
		buffer2[5] = ("Reason", reason);
		instance2.Info((ELogModule)86, (ELogAuthor)51, "[b1123700] Dump cached velocity infos", (ReadOnlySpan<(string, object)>)buffer2);
		string text = "";
		if (onlyLast)
		{
			int count = VelocityInfoCacheArray.Count;
			text += VelocityInfoCacheArray[count - 1].Dump();
		}
		else
		{
			foreach (VelocityCacheInfo item2 in VelocityInfoCacheArray)
			{
				text += item2.Dump();
			}
		}
		Log.Instance.Info((ELogModule)86, (ELogAuthor)51, "[b1123700] DumpInfos", new ReadOnlySpan<(string, object)>(("Info", (object)text)));
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		UeMovementTickManageComponent ueMovementTickManageComponent = (UeMovementTickManageComponent)(object)componentTemplate;
		if (ueMovementTickManageComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (ueMovementTickManageComponent.MoveComponent == null)
		{
			MoveComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComponent), "MoveComponent"))
		{
			return false;
		}
		if (ueMovementTickManageComponent.AnimComp == null)
		{
			AnimComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AnimComp), "AnimComp"))
		{
			return false;
		}
		if (ueMovementTickManageComponent.VehiclePerformComp == null)
		{
			VehiclePerformComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)VehiclePerformComp), "VehiclePerformComp"))
		{
			return false;
		}
		if (ueMovementTickManageComponent.CharacterMoveComp == null)
		{
			CharacterMoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CharacterMoveComp), "CharacterMoveComp"))
		{
			return false;
		}
		if (ueMovementTickManageComponent.DebugComp == null)
		{
			DebugComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DebugComp), "DebugComp"))
		{
			return false;
		}
		if (ueMovementTickManageComponent.SkelTickMgr == null)
		{
			SkelTickMgr = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkelTickMgr), "SkelTickMgr"))
		{
			return false;
		}
		FixFacingForVelocity = ueMovementTickManageComponent.FixFacingForVelocity;
		FixFacingTurnSpeed = ueMovementTickManageComponent.FixFacingTurnSpeed;
		ProxyTickCount = ueMovementTickManageComponent.ProxyTickCount;
		ProxyTickDelta = ueMovementTickManageComponent.ProxyTickDelta;
		TickModeInternal = ueMovementTickManageComponent.TickModeInternal;
		HasMove = ueMovementTickManageComponent.HasMove;
		ModelBufferTimeLength = ueMovementTickManageComponent.ModelBufferTimeLength;
		OldMeshTransform = ueMovementTickManageComponent.OldMeshTransform;
		if (ueMovementTickManageComponent.OldActorLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OldActorLocation), "OldActorLocation"))
		{
			return false;
		}
		if (ueMovementTickManageComponent.OldActorRotator != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OldActorRotator), "OldActorRotator"))
		{
			return false;
		}
		ForbiddenTickPoseInternal = ueMovementTickManageComponent.ForbiddenTickPoseInternal;
		if ((UnrealScriptStructProxy)(object)ueMovementTickManageComponent.UroParams == (UnrealScriptStructProxy)null)
		{
			UroParams = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)UroParams), "UroParams"))
		{
			return false;
		}
		TeleportLockInternal = ueMovementTickManageComponent.TeleportLockInternal;
		Frozen = ueMovementTickManageComponent.Frozen;
		DebugLastTickFrame = ueMovementTickManageComponent.DebugLastTickFrame;
		EnableVelocityInfoCache = ueMovementTickManageComponent.EnableVelocityInfoCache;
		if (ueMovementTickManageComponent.VelocityInfoCacheArray == null)
		{
			VelocityInfoCacheArray = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)VelocityInfoCacheArray), "VelocityInfoCacheArray"))
		{
			return false;
		}
		VelocityInfoFrameSize = ueMovementTickManageComponent.VelocityInfoFrameSize;
		FrameCounter = ueMovementTickManageComponent.FrameCounter;
		LastFrame = ueMovementTickManageComponent.LastFrame;
		if (ueMovementTickManageComponent.TmpVectorField == null)
		{
			TmpVectorField = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpVectorField), "TmpVectorField"))
		{
			return false;
		}
		return true;
	}
}
