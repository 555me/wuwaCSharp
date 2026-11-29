using System;
using AkiClient.Game.Aki.Data.Level.AssistedWalk;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move.AttachMove;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move.AssistedWalk;

public class AssistedWalkLeaderLogic : AttachMoveLogic
{
	private CharacterActorComponent? ActorComp;

	private BaseMoveComponent? MoveComp;

	private CharacterAnimationComponent? AnimComp;

	private UeMovementTickManageComponent? UeMovementComp;

	private UKuroAnimInstanceChar? AnimInstance;

	private int AssistedWalkTagId;

	private readonly Vector TempVector = Vector.Create();

	private float LastMoveSpeed2D;

	private bool HasLastInput;

	private bool AnimInAssistedWalking;

	private FollowerAttachHelper? FollowerAttachHelper;

	private Entity? FollowerEntity;

	private CharacterActorComponent? FollowerActorComp;

	private UKuroAnimInstanceChar? FollowerAnimInstance;

	private bool IsCorrectingLeaderPos;

	private float CorrectionElapsed;

	private readonly Vector CorrectionStartPos = Vector.Create();

	private bool HasLoggedCorrectionDone;

	private readonly Vector CorrectionTmpVec = Vector.Create();

	private double FollowerCorrectionStartZ;

	private Nullable FollowerCorrectionSocketName;

	private readonly Vector FollowerPreAttachTmpVec = Vector.Create();

	private readonly Transform FollowerSocketTransformInActor = Transform.Create();

	private readonly Transform FollowerLeaderWorldTransform = Transform.Create();

	private readonly Transform FollowerSocketWorldTransform = Transform.Create();

	private readonly Transform FollowerTargetWorldTransform = Transform.Create();

	private CharacterActorComponent? CapsuleModifiedLeader;

	private float OriginalLeaderRadius;

	private readonly Vector CapsuleLocalOffset = Vector.Create();

	private SightLockMode LastSightLockMode;

	protected new AssistedWalkParams? Params
	{
		get
		{
			return base.Params as AssistedWalkParams;
		}
		set
		{
			base.Params = value;
		}
	}

	private AssistedWalkParams AssistedWalkParams => Params ?? CSharpScript.Game.NewWorld.Character.Common.Component.Move.AssistedWalk.AssistedWalkParams.Default;

	public override void StopMove()
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		Action exitCallback = ExitCallback;
		ExitCallback = null;
		if (!InState)
		{
			ClearLeaderAssistedWalkTag();
			ClearLeaderComponents();
			exitCallback?.Invoke();
			return;
		}
		ActorComp?.ClearInput();
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null)
		{
			TsBaseCharacter actor = actorComp.Actor;
			if (actor != null)
			{
				((ACharacter)actor).SetAnimRootMotionTranslationScale(1f);
			}
		}
		if (ArePartnerComponentsAlive())
		{
			ResetLeaderState();
			WriteAnimLogicParams(entering: false);
		}
		AnimInstance = null;
		AssistedWalkUtils.Instance.RestoreSightLockMode(ActorComp, LastSightLockMode);
		ClearLeaderAssistedWalkTag();
		RemoveTags(TagComp, Params?.LeaderGameplayTagList);
		DetachFollowerFromLeader();
		RestoreLeaderCapsule();
		Log instance = Log.Instance;
		(string, object) reference = ("PbDataId", ActorComp?.CreatureData.GetPbDataId());
		instance.Info((ELogModule)85, (ELogAuthor)43, "[AttachMove][AssistedWalk][Leader] StopMove", new ReadOnlySpan<(string, object)>(in reference));
		base.StopMove();
		ClearLeaderComponents();
		exitCallback?.Invoke();
	}

	public void StartLeaderAssistedWalkWithData(Entity entity, BP_AssistedWalkConfig_C data, Action? endCallback = null, bool waitAnim = true)
	{
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		if (InState)
		{
			StopMove();
		}
		InitComponents(entity);
		if (MoveComp == null || AnimComp == null)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("PbDataId", ActorComp?.CreatureData.GetPbDataId());
			instance.Error((ELogModule)85, (ELogAuthor)43, "[AttachMove][AssistedWalk][Leader] Start 组件无效", new ReadOnlySpan<(string, object)>(in reference));
			return;
		}
		PrepareAttachMove(entity, data, endCallback);
		Params = new AssistedWalkParams(data);
		ActorComp?.ClearInput();
		UAnimInstance? mainAnimInstance = AnimComp.MainAnimInstance;
		AnimInstance = (UKuroAnimInstanceChar?)(object)((mainAnimInstance is UKuroAnimInstanceChar) ? mainAnimInstance : null);
		WriteAnimLogicParams(entering: true, waitAnim);
		AssistedWalkTagId = GameplayTagDefine.EGameplayTagId["角色.Common.地区运动状态.搀扶行走"];
		SetOnlyTag(TagComp, AssistedWalkTagId, add: true, "[AttachMove][AssistedWalk][Leader] Start");
		AddTags(TagComp, Params.LeaderGameplayTagList);
		MoveComp.SetMaxSpeed(Params.BaseMoveSpeed);
		LastMoveSpeed2D = 0f;
		HasLastInput = false;
		AnimInAssistedWalking = false;
		ClearLeaderDrivenFollowerState();
		LastSightLockMode = AssistedWalkUtils.Instance.SaveAndDisableSightLockMode(ActorComp);
		Log instance2 = Log.Instance;
		(string, object) reference2 = ("PbDataId", ActorComp?.CreatureData.GetPbDataId());
		instance2.Info((ELogModule)85, (ELogAuthor)43, "[AttachMove][AssistedWalk][Leader] StartMove", new ReadOnlySpan<(string, object)>(in reference2));
	}

	public override void UpdateMove(float deltaSeconds)
	{
		if (InState)
		{
			if (MoveComp == null || AnimComp == null || ActorComp == null)
			{
				Log instance = Log.Instance;
				(string, object) reference = ("PbDataId", ActorComp?.CreatureData.GetPbDataId());
				instance.Error((ELogModule)85, (ELogAuthor)43, "[AttachMove][AssistedWalk][Leader] UpdateMove 组件无效", new ReadOnlySpan<(string, object)>(in reference));
			}
			else
			{
				UpdateLeaderMove(deltaSeconds);
				UpdateLeaderPositionCorrection(deltaSeconds);
				WriteAnimLogicParamsPerFrame();
			}
		}
	}

	public override bool IsMoving()
	{
		return InState;
	}

	public override void Dispose()
	{
		StopMove();
	}

	public override void StartAssistedWalk()
	{
		StartLeaderPositionCorrectionByNotify();
		((ACharacter)ActorComp.Actor).SetAnimRootMotionTranslationScale(0f);
	}

	public override void EnterAssistedWalkIdle()
	{
		ExecuteFollowerAttachByNotify();
		((ACharacter)ActorComp.Actor).SetAnimRootMotionTranslationScale(1f);
	}

	public override void EnterAssistedWalking()
	{
		if (InState)
		{
			AnimInAssistedWalking = true;
		}
	}

	public override void LeftAssistedWalking()
	{
		if (InState)
		{
			AnimInAssistedWalking = false;
			HasLastInput = false;
		}
	}

	private void UpdateLeaderMove(float deltaSeconds)
	{
		float maxDeltaSeconds = Math.Min(deltaSeconds * 1000f * CharacterModel.Instance.InverseSelfCenteredTimeDilation, 166f) * 0.001f;
		ActorComp.SetOverrideTurnSpeed(AssistedWalkParams.LeaderTurnSpeed);
		LastMoveSpeed2D = 0f;
		Vector actorForwardProxy = ActorComp.ActorForwardProxy;
		UAnimInstance? shellAnimInstance = AnimComp.ShellAnimInstance;
		if (shellAnimInstance == null || !shellAnimInstance.HasKuroRootMotionAnim())
		{
			if (ActorComp.InputDirectProxy.SizeSquared2D() > 1E-08)
			{
				HasLastInput = true;
				MoveForwardOnce(actorForwardProxy, maxDeltaSeconds, "[AttachMove][AssistedWalk][Leader] Move");
			}
			else if (AnimInAssistedWalking && HasLastInput)
			{
				MoveForwardOnce(actorForwardProxy, maxDeltaSeconds, "[AttachMove][AssistedWalk][Leader] HoldLastInput Move");
			}
		}
	}

	private void MoveForwardOnce(Vector forward, float maxDeltaSeconds, string reason)
	{
		float baseMoveSpeed = AssistedWalkParams.BaseMoveSpeed;
		TempVector.DeepCopy(forward);
		TempVector.MultiplyEqual((double)(maxDeltaSeconds * baseMoveSpeed));
		Vector actorLocationProxy = ActorComp.ActorLocationProxy;
		double x = actorLocationProxy.X;
		double y = actorLocationProxy.Y;
		MoveComp.MoveCharacter(TempVector, maxDeltaSeconds, reason);
		double num = actorLocationProxy.X - x;
		double num2 = actorLocationProxy.Y - y;
		LastMoveSpeed2D = (float)Math.Sqrt(num * num + num2 * num2) / maxDeltaSeconds;
	}

	private void ResetLeaderState()
	{
		if (MoveComp != null)
		{
			MoveComp.ResetMaxSpeed(null);
			MoveComp.ResetTurnRate();
		}
	}

	private void StartLeaderPositionCorrectionByNotify()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (EnsureFollowerContext("StartAssistedWalk"))
		{
			IsCorrectingLeaderPos = true;
			CorrectionElapsed = 0f;
			HasLoggedCorrectionDone = false;
			CorrectionStartPos.DeepCopy(ActorComp.ActorLocationProxy);
			FollowerCorrectionStartZ = FollowerActorComp.ActorLocationProxy.Z;
			FollowerCorrectionSocketName = new FName(AssistedWalkParams.AttachSocket);
		}
	}

	private void ExecuteFollowerAttachByNotify()
	{
		IsCorrectingLeaderPos = false;
		if (EnsureFollowerContext("EnterAssistedWalkIdle"))
		{
			Entity followerEntity = FollowerEntity;
			_ = FollowerActorComp;
			CharacterActorComponent actorComp = ActorComp;
			FollowerAttachHelper = new FollowerAttachHelper();
			FollowerAttachHelper.Init(followerEntity);
			if (!FollowerAttachHelper.AttachToLeader(actorComp, AssistedWalkParams.AttachSocket, AssistedWalkParams.AttachTransform))
			{
				Log.Instance.Error((ELogModule)85, (ELogAuthor)43, "[AttachMove][AssistedWalk][Leader] EnterAssistedWalkIdle: Attach 失败，终止搀扶", default(ReadOnlySpan<(string, object)>));
				FollowerAttachHelper = null;
				ReleaseLeaderInputControl();
				StopRelationAfterAttachFailed();
			}
			else
			{
				ApplyLeaderCapsuleExpansion(actorComp, followerEntity);
				ReleaseLeaderInputControl();
			}
		}
	}

	private void UpdateLeaderPositionCorrection(float deltaSeconds)
	{
		if (!IsCorrectingLeaderPos)
		{
			return;
		}
		if (ActorComp == null || FollowerActorComp == null)
		{
			IsCorrectingLeaderPos = false;
			return;
		}
		(Transform, float)? tuple = AttachMoveUtils.Instance.PreviewLeaderTransform(ActorComp, FollowerActorComp, AssistedWalkParams.AttachSocket, AssistedWalkParams.AttachTransform);
		if (tuple.HasValue)
		{
			Vector location = tuple.Value.Item1.GetLocation();
			CorrectionElapsed += deltaSeconds;
			float num = 1f;
			float num2 = Math.Min(CorrectionElapsed / num, 1f);
			Vector actorLocationProxy = ActorComp.ActorLocationProxy;
			CorrectionTmpVec.DeepCopy(location);
			CorrectionTmpVec.SubtractionEqual(CorrectionStartPos);
			CorrectionTmpVec.MultiplyEqual((double)num2);
			CorrectionTmpVec.AdditionEqual(CorrectionStartPos);
			CorrectionTmpVec.Z = actorLocationProxy.Z;
			CorrectionTmpVec.SubtractionEqual(actorLocationProxy);
			if (!CorrectionTmpVec.IsNearlyZero(9.999999747378752E-05))
			{
				TempVector.DeepCopy(CorrectionTmpVec);
				MoveComp.MoveCharacter(TempVector, deltaSeconds, "[AttachMove][AssistedWalk][Leader] PosCorrection");
			}
			UpdateFollowerPreAttachZ(num2);
			if (num2 >= 1f && !HasLoggedCorrectionDone)
			{
				HasLoggedCorrectionDone = true;
			}
		}
	}

	private void UpdateFollowerPreAttachZ(float alpha)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp == null)
		{
			return;
		}
		TsBaseCharacter actor = actorComp.Actor;
		bool? flag;
		if (actor == null)
		{
			flag = null;
		}
		else
		{
			USkeletalMeshComponent mesh = ((ACharacter)actor).Mesh;
			flag = ((mesh != null) ? new bool?(((UnrealObject)mesh).IsValid()) : ((bool?)null));
		}
		bool? flag2 = flag;
		if (flag2 != true || FollowerActorComp == null)
		{
			return;
		}
		Nullable followerCorrectionSocketName = FollowerCorrectionSocketName;
		if (followerCorrectionSocketName.HasValue)
		{
			Transform followerSocketTransformInActor = FollowerSocketTransformInActor;
			FTransformDouble val = ((USceneComponent)((ACharacter)ActorComp.Actor).Mesh).D_GetSocketTransform(followerCorrectionSocketName.Value, (ERelativeTransformSpace)1);
			followerSocketTransformInActor.FromUeTransform(ref val);
			Transform followerLeaderWorldTransform = FollowerLeaderWorldTransform;
			val = ActorComp.ActorTransform;
			followerLeaderWorldTransform.FromUeTransform(ref val);
			FollowerSocketTransformInActor.ComposeTransforms(FollowerLeaderWorldTransform, FollowerSocketWorldTransform);
			AssistedWalkParams.AttachTransform.ComposeTransforms(FollowerSocketWorldTransform, FollowerTargetWorldTransform);
			double z = FollowerTargetWorldTransform.GetLocation().Z;
			Vector actorLocationProxy = FollowerActorComp.ActorLocationProxy;
			double num = MathUtils.Instance.Lerp(FollowerCorrectionStartZ, z, (double)alpha);
			if (!(Math.Abs(actorLocationProxy.Z - num) <= 1E-08))
			{
				FollowerPreAttachTmpVec.DeepCopy(actorLocationProxy);
				FollowerPreAttachTmpVec.Z = num;
				FollowerActorComp.SetActorLocation(FollowerPreAttachTmpVec.ToUeVector(false), "[AttachMove][AssistedWalk][Follower] PreAttachZCorrection", sweep: false);
			}
		}
	}

	private bool EnsureFollowerContext(string context)
	{
		bool flag = FollowerEntity != null && FollowerActorComp != null;
		if (!ResolveFollowerContext())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Context", context);
			ref(string, object) reference = ref buffer[1];
			BaseTagComponent? tagComp = TagComp;
			reference = ("LeaderEntityId", (tagComp != null) ? ((ObjectBase)((EntityComponent)tagComp).Entity).Id : 0);
			instance.Warn((ELogModule)85, (ELogAuthor)43, "[AttachMove][AssistedWalk][Leader] 获取 Follower 上下文失败", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		return true;
	}

	private void CacheFollowerAnimInstance()
	{
		if (FollowerAnimInstance == null && FollowerEntity != null)
		{
			UAnimInstance? obj = FollowerEntity.GetComponent<CharacterAnimationComponent>()?.MainAnimInstance;
			FollowerAnimInstance = (UKuroAnimInstanceChar?)(object)((obj is UKuroAnimInstanceChar) ? obj : null);
		}
	}

	private bool ResolveFollowerContext()
	{
		if (FollowerEntity != null && FollowerActorComp != null)
		{
			CacheFollowerAnimInstance();
			return true;
		}
		BaseTagComponent? tagComp = TagComp;
		int entityId = ((tagComp != null) ? ((ObjectBase)((EntityComponent)tagComp).Entity).Id : 0);
		AttachMoveRelation? relationByEntityId = AttachMoveUtils.Instance.GetRelationByEntityId(entityId);
		object obj;
		if (relationByEntityId == null)
		{
			obj = null;
		}
		else
		{
			BaseActorComponent? followerActor = relationByEntityId.FollowerActor;
			obj = ((followerActor != null) ? ((EntityComponent)followerActor).Entity : null);
		}
		Entity val = (Entity)obj;
		CharacterActorComponent characterActorComponent = ((val != null) ? val.GetComponent<CharacterActorComponent>() : null);
		if (val == null || characterActorComponent == null)
		{
			return false;
		}
		FollowerEntity = val;
		FollowerActorComp = characterActorComponent;
		CacheFollowerAnimInstance();
		return true;
	}

	private void TryCacheFollowerContextSilently()
	{
		ResolveFollowerContext();
	}

	private void StopRelationAfterAttachFailed()
	{
		BaseTagComponent? tagComp = TagComp;
		int entityId = ((tagComp != null) ? ((ObjectBase)((EntityComponent)tagComp).Entity).Id : 0);
		AttachMoveUtils.Instance.GetRelationByEntityId(entityId)?.StopFn?.Invoke();
	}

	private void ReleaseLeaderInputControl()
	{
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null)
		{
			Entity entity = ((EntityComponent)actorComp).Entity;
			if (entity != null)
			{
				entity.GetComponent<CharacterCustomActionComponent>()?.AddCustomSetPlayerControl(forbid: false);
			}
		}
	}

	private void DetachFollowerFromLeader()
	{
		FollowerAttachHelper?.DetachFromLeader();
		FollowerAttachHelper = null;
	}

	private void ClearLeaderDrivenFollowerState()
	{
		FollowerAttachHelper = null;
		FollowerEntity = null;
		FollowerActorComp = null;
		FollowerAnimInstance = null;
		IsCorrectingLeaderPos = false;
		CorrectionElapsed = 0f;
		HasLoggedCorrectionDone = false;
		FollowerCorrectionStartZ = 0.0;
		FollowerCorrectionSocketName = null;
		CapsuleModifiedLeader = null;
		OriginalLeaderRadius = 0f;
		CapsuleLocalOffset.Reset();
	}

	private void ApplyLeaderCapsuleExpansion(CharacterActorComponent leader, Entity followerEntity)
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent component = followerEntity.GetComponent<CharacterActorComponent>();
		if (component == null)
		{
			return;
		}
		TsBaseCharacter actor = leader.Actor;
		if (actor == null)
		{
			return;
		}
		UCapsuleComponent capsuleComponent = ((ACharacter)actor).CapsuleComponent;
		if (((capsuleComponent != null) ? new bool?(((UnrealObject)capsuleComponent).IsValid()) : ((bool?)null)) == true)
		{
			float scaledRadius = leader.ScaledRadius;
			float scaledRadius2 = component.ScaledRadius;
			Vector actorLocationProxy = leader.ActorLocationProxy;
			Vector actorLocationProxy2 = component.ActorLocationProxy;
			Vector correctionTmpVec = CorrectionTmpVec;
			correctionTmpVec.DeepCopy(actorLocationProxy2);
			correctionTmpVec.SubtractionEqual(actorLocationProxy);
			correctionTmpVec.Z = 0.0;
			double num = correctionTmpVec.Size2D();
			if (!(num < 1E-08))
			{
				correctionTmpVec.MultiplyEqual((double)scaledRadius / num);
				leader.ActorQuatProxy.UnRotateVector(correctionTmpVec, CapsuleLocalOffset);
				correctionTmpVec.AdditionEqual(actorLocationProxy);
				leader.SetActorLocationAndRotationExceptMesh(correctionTmpVec.ToUeVector(false), leader.ActorRotation, "AssistedWalk.CapsuleExpand");
				OriginalLeaderRadius = scaledRadius;
				CapsuleModifiedLeader = leader;
				leader.SetRadiusAndHalfHeight(scaledRadius + scaledRadius2, leader.ScaledHalfHeight, bUpdateOverlaps: false);
			}
		}
	}

	private void RestoreLeaderCapsule()
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent capsuleModifiedLeader = CapsuleModifiedLeader;
		if (capsuleModifiedLeader != null)
		{
			TsBaseCharacter actor = capsuleModifiedLeader.Actor;
			if (((actor != null) ? new bool?(((UnrealObject)actor).IsValid()) : ((bool?)null)) == true)
			{
				Vector correctionTmpVec = CorrectionTmpVec;
				capsuleModifiedLeader.ActorQuatProxy.RotateVector(CapsuleLocalOffset, correctionTmpVec);
				correctionTmpVec.MultiplyEqual(-1.0);
				correctionTmpVec.AdditionEqual(capsuleModifiedLeader.ActorLocationProxy);
				capsuleModifiedLeader.SetActorLocationAndRotationExceptMesh(correctionTmpVec.ToUeVector(false), capsuleModifiedLeader.ActorRotation, "AssistedWalk.CapsuleRestore", sweep: false);
				capsuleModifiedLeader.SetRadiusAndHalfHeight(OriginalLeaderRadius, capsuleModifiedLeader.HalfHeight, bUpdateOverlaps: false);
				CapsuleModifiedLeader = null;
				return;
			}
		}
		CapsuleModifiedLeader = null;
	}

	private void WriteAnimLogicParams(bool entering, bool waitAnim = true)
	{
		UKuroAnimInstanceChar? animInstance = AnimInstance;
		UAbpLogicParams val = ((animInstance != null) ? animInstance.LogicParams : null);
		if (val != null)
		{
			val.bHelpedAssistedWalk = false;
			val.bSkipEnterAssistedWalkAnim = entering && !waitAnim;
			val.AssistedWalkAnimRate = (entering ? GetAnimRate() : ((float)AssistedWalkParams.AnimSpeedRateRange.X));
			val.bInAssistedWalking = false;
		}
	}

	private void WriteAnimLogicParamsPerFrame()
	{
		float animRate = GetAnimRate();
		bool bInAssistedWalking = IsActivelyAssistedWalking();
		UKuroAnimInstanceChar? animInstance = AnimInstance;
		UAbpLogicParams val = ((animInstance != null) ? animInstance.LogicParams : null);
		if (val != null)
		{
			val.AssistedWalkAnimRate = animRate;
			val.bInAssistedWalking = bInAssistedWalking;
		}
		TryCacheFollowerContextSilently();
		UKuroAnimInstanceChar? followerAnimInstance = FollowerAnimInstance;
		UAbpLogicParams val2 = ((followerAnimInstance != null) ? followerAnimInstance.LogicParams : null);
		if (val2 != null)
		{
			val2.AssistedWalkAnimRate = animRate;
			val2.bInAssistedWalking = bInAssistedWalking;
		}
	}

	private float GetAnimRate()
	{
		AssistedWalkParams assistedWalkParams = AssistedWalkParams;
		Vector2D animSpeedRateRange = assistedWalkParams.AnimSpeedRateRange;
		if (!InState || (double)assistedWalkParams.BaseMoveSpeed <= 1E-08)
		{
			return (float)animSpeedRateRange.X;
		}
		float num = LastMoveSpeed2D / assistedWalkParams.BaseMoveSpeed;
		return MathUtils.Instance.Clamp(num, (float)animSpeedRateRange.X, (float)animSpeedRateRange.Y);
	}

	private bool IsActivelyAssistedWalking()
	{
		if (!InState || ActorComp == null)
		{
			return false;
		}
		return ActorComp.InputDirectProxy.SizeSquared2D() > 1E-08;
	}

	private void InitComponents(Entity entity)
	{
		ActorComp = entity.GetComponent<CharacterActorComponent>();
		MoveComp = entity.GetComponent<BaseMoveComponent>();
		AnimComp = entity.GetComponent<CharacterAnimationComponent>();
		TagComp = entity.GetComponent<BaseTagComponent>();
		UeMovementComp = entity.GetComponent<UeMovementTickManageComponent>();
	}

	private void ClearLeaderAssistedWalkTag()
	{
		if (AssistedWalkTagId != 0)
		{
			SetOnlyTag(TagComp, AssistedWalkTagId, add: false, "[AttachMove][AssistedWalk][Leader] StopMove");
			AssistedWalkTagId = 0;
		}
	}

	private void ClearLeaderComponents()
	{
		ActorComp = null;
		MoveComp = null;
		AnimComp = null;
		UeMovementComp = null;
		AnimInstance = null;
		AnimInAssistedWalking = false;
		LastMoveSpeed2D = 0f;
		HasLastInput = false;
		ClearLeaderDrivenFollowerState();
	}

	private bool ArePartnerComponentsAlive()
	{
		AssistedWalkUtils instance = AssistedWalkUtils.Instance;
		CharacterActorComponent? actorComp = ActorComp;
		bool[] array = new bool[4];
		UeMovementTickManageComponent? ueMovementComp = UeMovementComp;
		array[0] = ueMovementComp == null || ((EntityComponent)ueMovementComp).Valid;
		BaseMoveComponent? moveComp = MoveComp;
		array[1] = moveComp == null || ((EntityComponent)moveComp).Valid;
		CharacterAnimationComponent? animComp = AnimComp;
		array[2] = animComp == null || ((EntityComponent)animComp).Valid;
		BaseTagComponent? tagComp = TagComp;
		array[3] = tagComp == null || ((EntityComponent)tagComp).Valid;
		return instance.ArePartnerComponentsAlive("[AttachMove][AssistedWalk][Leader] 兄弟组件已销毁，跳过状态恢复", actorComp, array);
	}
}
