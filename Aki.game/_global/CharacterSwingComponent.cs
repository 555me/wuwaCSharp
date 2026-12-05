using System;
using AkiClient.Game.Aki.Data.Level.Swing;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.NewWorld.Pawn.Controllers;
using UnrealEngine;

public class CharacterSwingComponent : EntityComponent
{
	private const long SWING_INTERVAL_TIME = 1000L;

	private readonly Vector ChairPosition = Vector.Create();

	private readonly Vector TempVector = Vector.Create();

	private readonly Vector TempVector2 = Vector.Create();

	private readonly Rotator TempRotator = Rotator.Create();

	private readonly Transform TempTransform = Transform.Create();

	private PawnChairController? ChairController;

	private CharacterActorComponent? ActorComp;

	private BaseMoveComponent? MoveComp;

	private CharacterAnimationComponent? AnimComp;

	private BaseTagComponent? TagComp;

	private SwingConfig? SwingConfig;

	private UKuroAnimInstanceChar? AnimInstance;

	private UAnimMontage? SwingMontage;

	private UAnimInstance? SwingAnimInstance;

	public bool IsSwinging;

	public bool IsStartSwing;

	public ESwingStateType SwingState;

	private bool Immediately;

	public double LastEndSwingTime;

	public override bool NeedStartInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		MoveComp = ((EntityComponent)this).Entity.GetComponent<BaseMoveComponent>();
		AnimComp = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>();
		TagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		return true;
	}

	protected override void OnTick(float delta)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Invalid comparison between Unknown and I4
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Invalid comparison between Unknown and I4
		if (IsStartSwing)
		{
			PawnChairController? chairController = ChairController;
			int num;
			if (chairController == null)
			{
				num = 0;
			}
			else
			{
				Entity? entity = chairController.Entity;
				num = ((((entity == null) ? ((bool?)null) : entity.GetComponent<SceneItemActorComponent>()?.GetIsSceneInteractionLoadCompleted()) == true) ? 1 : 0);
			}
			bool flag = (byte)num != 0;
			if ((SwingMontage != null) & flag)
			{
				SwingConfig? swingConfig = SwingConfig;
				if (swingConfig != null && swingConfig.IsRole)
				{
					OnStartRoleSwing();
				}
				else
				{
					OnStartSwing();
				}
				IsStartSwing = false;
			}
		}
		if ((int)SwingState == 1 || (int)SwingState == 2)
		{
			BaseMoveComponent? moveComp = MoveComp;
			if (moveComp != null && moveComp.HasMoveInput)
			{
				ExitLoopSwing();
			}
		}
	}

	public void StartSwing(string daPath, int chairPbDataId, bool? immediately = false)
	{
		bool valueOrDefault = immediately == true;
		if (!immediately.HasValue)
		{
			valueOrDefault = false;
			immediately = valueOrDefault;
		}
		if (IsSwinging || IsStartSwing)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", ActorComp?.CreatureData.GetPbDataId());
			buffer[1] = ("Chair", chairPbDataId);
			instance.Warn((ELogModule)29, (ELogAuthor)43, "[CharacterSwing] 正在荡秋千", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			if (!GetChairController(chairPbDataId))
			{
				return;
			}
			Immediately = immediately.Value;
			InitConfig(daPath, (UAnimMontage? result, string _) =>
			{
				if (result != null && ((UnrealObject)result).IsValid())
				{
					SwingMontage = result;
					IsStartSwing = true;
				}
			});
		}
	}

	public void StartRoleSwing(string daPath, int chairPbDataId, bool immediately = false)
	{
		if (Time.Instance.Now - LastEndSwingTime < 1000.0 || ActorComp == null)
		{
			return;
		}
		if (IsSwinging || IsStartSwing)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", ActorComp?.CreatureData.GetPbDataId());
			buffer[1] = ("Chair", chairPbDataId);
			instance.Warn((ELogModule)29, (ELogAuthor)43, "[CharacterSwing] 正在荡秋千", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		if (!GetChairController(chairPbDataId))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("PbDataId", ActorComp?.CreatureData.GetPbDataId());
			buffer2[1] = ("Chair", chairPbDataId);
			instance2.Warn((ELogModule)29, (ELogAuthor)43, "[CharacterSwing] 椅子Entity或ChairController无效", (ReadOnlySpan<(string, object)>)buffer2);
			return;
		}
		Immediately = immediately;
		int pbDataId = ActorComp.CreatureData.GetPbDataId();
		int baseRoleId = RoleConfig.Instance.GetBaseRoleId(pbDataId);
		InitRoleConfig(baseRoleId, daPath, (UAnimMontage? result, string _) =>
		{
			if (result != null && ((UnrealObject)result).IsValid())
			{
				SwingMontage = result;
				IsStartSwing = true;
			}
		});
	}

	public void LeftStartSwing()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)SwingState == 1)
		{
			ChangeSwingState((ESwingStateType)2);
		}
	}

	public void ExitLoopSwing()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Invalid comparison between Unknown and I4
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Invalid comparison between Unknown and I4
		if (!IsSwinging)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("PbDataId", ActorComp?.CreatureData.GetPbDataId());
			instance.Warn((ELogModule)29, (ELogAuthor)43, "[CharacterSwing] 重复退出荡秋千", new ReadOnlySpan<(string, object)>(in reference));
		}
		else if ((int)SwingState == 1 || (int)SwingState == 2)
		{
			SwingConfig? swingConfig = SwingConfig;
			if (swingConfig != null && swingConfig.ExitImmediately)
			{
				ExitSwingImmediately();
			}
			else
			{
				ChangeSwingState((ESwingStateType)3);
			}
		}
	}

	public void LeftLoopSwing()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if ((int)SwingState == 3)
		{
			ChangeSwingState((ESwingStateType)4);
			StandUp();
			ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
			{
				Mode = (EMovementMode)3,
				Context = "[CharacterSwingComponent.LeftLoopSwing]"
			});
		}
	}

	public void LeftEndSwing()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Invalid comparison between Unknown and I4
		if ((int)SwingState != 0)
		{
			if ((int)SwingState == 1 || (int)SwingState == 2)
			{
				ChangeSwingState((ESwingStateType)3);
			}
			if ((int)SwingState == 3)
			{
				LeftLoopSwing();
			}
			if ((int)SwingState == 4)
			{
				FinishSwing();
			}
		}
	}

	private void OnStartSwing()
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		UAnimInstance? obj = AnimComp?.MainAnimInstance;
		AnimInstance = (UKuroAnimInstanceChar?)(object)((obj is UKuroAnimInstanceChar) ? obj : null);
		UKuroAnimInstanceChar? animInstance = AnimInstance;
		if (((animInstance != null) ? animInstance.LogicParams : null) == null)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)43, "[CharacterSwing] 开始荡秋千失败，AnimInstance异常", default(ReadOnlySpan<(string, object)>));
			return;
		}
		ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)6,
			CustomMode = 14,
			Context = "[CharacterSwingComponent.StartSwing]"
		});
		if (!SitOnChair())
		{
			ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
			{
				Mode = (EMovementMode)3,
				Context = "[CharacterSwingComponent.StartSwing.Rollback]"
			});
			return;
		}
		ChangeSwingState((ESwingStateType)1);
		if (Immediately)
		{
			ChangeSwingState((ESwingStateType)2);
		}
	}

	private void OnStartRoleSwing()
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		UAnimInstance? obj = AnimComp?.MainAnimInstance;
		AnimInstance = (UKuroAnimInstanceChar?)(object)((obj is UKuroAnimInstanceChar) ? obj : null);
		UKuroAnimInstanceChar? animInstance = AnimInstance;
		if (((animInstance != null) ? animInstance.LogicParams : null) == null)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)43, "[CharacterSwing] 开始荡秋千失败，AnimInstance异常", default(ReadOnlySpan<(string, object)>));
			return;
		}
		ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)6,
			CustomMode = 14,
			Context = "[CharacterSwingComponent.StartSwing]"
		});
		if (!SitOnChair())
		{
			ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
			{
				Mode = (EMovementMode)3,
				Context = "[CharacterSwingComponent.StartSwing.Rollback]"
			});
			return;
		}
		ChangeSwingState((ESwingStateType)1);
		if (Immediately)
		{
			ChangeSwingState((ESwingStateType)2);
		}
	}

	private bool SitOnChair()
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		PawnChairController? chairController = ChairController;
		object obj;
		if (chairController == null)
		{
			obj = null;
		}
		else
		{
			Entity? entity = chairController.Entity;
			obj = ((entity != null) ? entity.GetComponent<SceneItemActorComponent>() : null);
		}
		SceneItemActorComponent sceneItemActorComponent = (SceneItemActorComponent)obj;
		if (ChairController == null || sceneItemActorComponent == null)
		{
			return false;
		}
		ChairController.Possess(((EntityComponent)this).Entity);
		ChairController.IgnoreCollision();
		IgnoreCollision(ChairController.Entity);
		Vector sitLocation = ChairController.GetSitLocation();
		Vector forwardDirection = ChairController.GetForwardDirection();
		forwardDirection.Multiply((double)SwingConfig.StandUpMoveAwayDist, ChairPosition);
		ChairPosition.AdditionEqual(sitLocation);
		forwardDirection.Rotation((IRotator)(object)TempRotator);
		ActorComp?.SetActorLocationAndRotation(ChairPosition.ToUeVector(false), TempRotator.ToUeRotator(), "[CharacterSwingComponent] SitOnChair");
		ActorComp?.ClearInput();
		Nullable val = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>()?.GetMeshTransform();
		if (!AttachToSocket(sceneItemActorComponent))
		{
			return false;
		}
		if (val.HasValue && SwingConfig.SitOnModelBufferTime > 10)
		{
			((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>()?.SetModelBuffer(val.Value, SwingConfig.SitOnModelBufferTime);
		}
		ChangeSitDownTag(value: true);
		return true;
	}

	private void StandUp()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected Obj, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		ChairController?.ResetCollision();
		ChairController?.UnPossess(((EntityComponent)this).Entity);
		if (ChairController?.Entity != null)
		{
			ResetCollision(ChairController.Entity);
		}
		ResetAttach();
		TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			ChangeSitDownTag(value: false);
		}), 1000f, (Stat)null, (string)null, true, 1f);
		SwingConfig? swingConfig = SwingConfig;
		if (swingConfig != null && swingConfig.ExitImmediately)
		{
			ResetActor();
			return;
		}
		Nullable val = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>()?.GetMeshTransform();
		ActorComp?.SetActorLocation(ChairPosition.ToUeVector(false), "[CharacterSwingComponent] SitOnChair", sweep: false);
		if (val.HasValue && SwingConfig.StandUpModelBufferTime > 10)
		{
			((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>()?.SetModelBuffer(val.Value, SwingConfig.StandUpModelBufferTime);
		}
		ResetActor();
	}

	private void ResetActor()
	{
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		if (ChairController != null)
		{
			TempVector.DeepCopy(ChairController.GetForwardDirection());
		}
		else
		{
			TempVector.DeepCopy(ActorComp.ActorForwardProxy);
		}
		Vector.VectorPlaneProject(TempVector, ActorComp.ActorGravityDirectProxy, TempVector2);
		if (!TempVector2.IsNearlyZero(9.999999747378752E-05))
		{
			TempVector2.Normalize(9.99999993922529E-09);
			ActorComp.ActorGravityDirectProxy.Multiply(-1.0, TempVector);
			MathUtils.Instance.LookRotationForwardFirst(TempVector2, TempVector, (object)TempRotator);
			ActorComp?.SetActorRotation(TempRotator.ToUeRotator(), "[CharacterSwingComponent] ResetActor", sweep: false);
		}
		ActorComp?.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(ActorComp.ActorForwardProxy));
		ActorComp?.SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)ActorComp.ActorForwardProxy));
		ActorComp?.ClearInput();
	}

	private void ChangeSitDownTag(bool value)
	{
		if (value)
		{
			BaseTagComponent? tagComp = TagComp;
			if (tagComp == null || !tagComp.HasTag(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.禁止坐下"]))
			{
				TagComp?.AddTag(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.禁止坐下"]);
			}
		}
		if (!value)
		{
			BaseTagComponent? tagComp2 = TagComp;
			if (tagComp2 != null && tagComp2.HasTag(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.禁止坐下"]))
			{
				TagComp?.RemoveTag(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.禁止坐下"]);
			}
		}
	}

	private bool AttachToSocket(SceneItemActorComponent chair)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		AActor? obj = (chair.GetInteractionMainActor() as SceneInteractionActor)?.GetActorByKey(SwingConfig.ReferenceActor);
		ASkeletalMeshActor val = (ASkeletalMeshActor)(object)((obj is ASkeletalMeshActor) ? obj : null);
		if (((val != null) ? val.SkeletalMeshComponent : null) == null)
		{
			StandUp();
			Log.Instance.Error((ELogModule)29, (ELogAuthor)43, "[CharacterSwing] 椅子ReferenceActor无效", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		SwingAnimInstance = val.SkeletalMeshComponent.GetAnimInstance();
		FName val2 = FNameUtil.GetDynamicFName(SwingConfig.AttachSocket) ?? FName.NAME_None;
		FTransformDouble val3 = ((USceneComponent)val.SkeletalMeshComponent).D_GetSocketTransform(val2, (ERelativeTransformSpace)0);
		FTransformDouble actorTransform = chair.ActorTransform;
		FTransformDouble relativeTransform = actorTransform.GetRelativeTransform(ref val3);
		TempTransform.FromUeTransform(ref relativeTransform);
		Vector tempVector = TempVector;
		FVectorDouble location = val3.GetLocation();
		tempVector.FromUeVector(ref location);
		if (TempVector.Equals(Vector.ZeroVectorProxy, 9.999999747378752E-05))
		{
			TempVector.DeepCopy(chair.ActorLocationProxy);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", chair?.CreatureData.GetPbDataId());
			buffer[1] = ("SocketName", val2);
			instance.Warn((ELogModule)29, (ELogAuthor)43, "[CharacterSwing] 找不到Socket", (ReadOnlySpan<(string, object)>)buffer);
		}
		((AActor)ActorComp.Actor).K2_AttachToComponent((USceneComponent)(object)val.SkeletalMeshComponent, val2, (EAttachmentRule)0, (EAttachmentRule)2, (EAttachmentRule)1, false, true);
		ActorComp.SetForbidSettingLocAndRot(forbid: false, EForbidSettingLocAndRotReason.Swing);
		((AActor)ActorComp.Actor).D_K2_SetActorRelativeLocation(SwingConfig.AttachLocation.ToUeVector(false), false, ref WorldGlobal.SweepHitResult, false);
		((AActor)ActorComp.Actor).K2_SetActorRelativeRotation(SwingConfig.AttachRotator.ToUeRotator(), false, ref WorldGlobal.SweepHitResult, false);
		ActorComp.ResetAllCachedTime();
		ActorComp.SetForbidSettingLocAndRot(forbid: true, EForbidSettingLocAndRotReason.Swing);
		return true;
	}

	private void ResetAttach()
	{
		((AActor)ActorComp.Actor).K2_DetachFromActor((EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1);
		ActorComp.SetForbidSettingLocAndRot(forbid: false, EForbidSettingLocAndRotReason.Swing);
	}

	private void IgnoreCollision(Entity chair)
	{
		SceneItemActorComponent component = chair.GetComponent<SceneItemActorComponent>();
		if (component != null && ((EntityComponent)component).Entity != null)
		{
			IgnoreActorsCollision(component, bCollision: true);
		}
		((UPrimitiveComponent)((ACharacter)ActorComp.Actor).CapsuleComponent).SetCollisionResponseToChannel((ECollisionChannel)2, (ECollisionResponse)0);
	}

	private void ResetCollision(Entity? chair)
	{
		((UPrimitiveComponent)((ACharacter)ActorComp.Actor).CapsuleComponent).SetCollisionResponseToChannel((ECollisionChannel)2, (ECollisionResponse)2);
		if (chair != null)
		{
			SceneItemActorComponent component = chair.GetComponent<SceneItemActorComponent>();
			if (component != null && ((EntityComponent)component).Entity != null)
			{
				IgnoreActorsCollision(component, bCollision: false);
			}
		}
	}

	private void IgnoreActorsCollision(SceneItemActorComponent actorComp, bool bCollision)
	{
		int pbDataId = ((EntityComponent)actorComp).Entity.GetComponent<CreatureDataComponent>()?.GetPbDataId() ?? 0;
		int? ownerEntity = CreatureModel.Instance.GetOwnerEntity(pbDataId);
		SceneItemActorComponent sceneItemActorComponent = null;
		if (ownerEntity.HasValue)
		{
			EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(ownerEntity.Value);
			sceneItemActorComponent = ((entityByPbDataId == null || !entityByPbDataId.Valid) ? actorComp : ((Entity)entityByPbDataId.Entity).GetComponent<SceneItemActorComponent>());
		}
		else
		{
			sceneItemActorComponent = actorComp;
		}
		TArray<AActor> val = new TArray<AActor>();
		sceneItemActorComponent.Owner.GetAttachedActors(ref val, true);
		int num = val.Num();
		for (int i = 0; i < num; i++)
		{
			AActor val2 = val.Get(i);
			TArray<AActor> val3 = new TArray<AActor>();
			val2.GetAttachedActors(ref val3, true);
			int num2 = val3.Num();
			for (int j = 0; j < num2; j++)
			{
				((UPrimitiveComponent)((ACharacter)ActorComp.Actor).CapsuleComponent).IgnoreActorWhenMoving(val3.Get(j), bCollision);
			}
		}
	}

	private void FinishSwing()
	{
		LastEndSwingTime = Time.Instance.Now;
		ChangeSwingState((ESwingStateType)0);
		SwingMontage = null;
		SwingAnimInstance = null;
		SwingConfig = null;
	}

	private void ExitSwingImmediately()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		ChangeSwingState((ESwingStateType)3);
		StandUp();
		ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)3,
			Context = "[CharacterSwingComponent.ExitSwingImmediately]"
		});
		FinishSwing();
	}

	private void InitConfig(string daPath, Action<UAnimMontage?, string> callback)
	{
		ResourceSystem.Instance.LoadTypeAsync("BP_CharacterSwingConfig_C", (Action)(() =>
		{
			ResourceSystem.Instance.LoadAsync<BP_CharacterSwingConfig_C>(daPath, (Action<BP_CharacterSwingConfig_C, string>)((BP_CharacterSwingConfig_C? result, string _) =>
			{
				if (result != null && ((UnrealObject)result).IsValid())
				{
					SwingConfig swingConfig = new SwingConfig();
					if (swingConfig.Init(result))
					{
						SwingConfig = swingConfig;
						ResourceSystem.Instance.LoadAsync<UAnimMontage>(SwingConfig.AnimMontagePath, callback, 100, "js_undefined");
					}
				}
			}), 100, "js_undefined");
		}), "js_undefined");
	}

	private void InitRoleConfig(int roleId, string daPath, Action<UAnimMontage?, string> callback)
	{
		ResourceSystem.Instance.LoadTypeAsync("BP_RoleSwingConfig_C", (Action)(() =>
		{
			ResourceSystem.Instance.LoadAsync<BP_RoleSwingConfig_C>(daPath, (Action<BP_RoleSwingConfig_C, string>)((BP_RoleSwingConfig_C? result, string _) =>
			{
				if (result != null && ((UnrealObject)result).IsValid())
				{
					SwingConfig swingConfig = new SwingConfig();
					if (swingConfig.InitRole(roleId, result))
					{
						SwingConfig = swingConfig;
						ResourceSystem.Instance.LoadAsync<UAnimMontage>(SwingConfig.AnimMontagePath, callback, 100, "js_undefined");
					}
				}
			}), 100, "js_undefined");
		}), "js_undefined");
	}

	private void ChangeSwingState(ESwingStateType type)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Invalid comparison between Unknown and I4
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected I4, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		UKuroAnimInstanceChar? animInstance = AnimInstance;
		if (((animInstance != null) ? animInstance.LogicParams : null) == null || SwingAnimInstance == null)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)43, "[CharacterSwing] 秋千状态切换失败，AnimInstance异常", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (type == SwingState && (int)type != 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", ActorComp?.CreatureData.GetPbDataId());
			buffer[1] = ("type", GetSwingStateName(type));
			instance.Error((ELogModule)29, (ELogAuthor)43, "[CharacterSwing] 重复设置荡秋千状态", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		SwingState = type;
		IsSwinging = (int)type > 0;
		AnimInstance.LogicParams.bSwingState = IsSwinging;
		AnimInstance.LogicParams.SwingStateType = type;
		switch ((int)type)
		{
		case 0:
			SwingAnimInstance.Montage_Stop(1f, (UAnimMontage)null);
			break;
		case 1:
			SwingAnimInstance.Montage_Play(SwingMontage, 1f, (EMontagePlayReturnType)0, 0f, true);
			break;
		case 4:
			SwingAnimInstance.Montage_JumpToSection(CharacterNameDefines.Instance.END_SECTION, SwingMontage);
			break;
		case 2:
		case 3:
			break;
		}
	}

	private bool GetChairController(int chairPbDataId)
	{
		WorldEntity? worldEntity = CreatureModel.Instance.GetEntityByPbDataId(chairPbDataId)?.Entity;
		PawnInteractNewComponent pawnInteractNewComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<PawnInteractNewComponent>() : null);
		SceneItemActorComponent sceneItemActorComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<SceneItemActorComponent>() : null);
		ChairController = pawnInteractNewComponent?.GetSubEntityInteractLogicController() as PawnChairController;
		if (worldEntity == null || pawnInteractNewComponent == null || sceneItemActorComponent == null || ChairController == null)
		{
			return false;
		}
		return true;
	}

	private static string GetSwingStateName(ESwingStateType type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected I4, but got Unknown
		return (int)type switch
		{
			0 => "None", 
			1 => "进入荡秋千", 
			2 => "荡秋千中", 
			3 => "预备离开秋千", 
			4 => "退出荡秋千", 
			_ => "", 
		};
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterSwingComponent characterSwingComponent = (CharacterSwingComponent)(object)componentTemplate;
		if (characterSwingComponent.ChairPosition != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ChairPosition), "ChairPosition"))
		{
			return false;
		}
		if (characterSwingComponent.TempVector != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempVector), "TempVector"))
		{
			return false;
		}
		if (characterSwingComponent.TempVector2 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempVector2), "TempVector2"))
		{
			return false;
		}
		if (characterSwingComponent.TempRotator != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempRotator), "TempRotator"))
		{
			return false;
		}
		if (characterSwingComponent.TempTransform != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempTransform), "TempTransform"))
		{
			return false;
		}
		if (characterSwingComponent.ChairController == null)
		{
			ChairController = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ChairController), "ChairController"))
		{
			return false;
		}
		if (characterSwingComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (characterSwingComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		if (characterSwingComponent.AnimComp == null)
		{
			AnimComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AnimComp), "AnimComp"))
		{
			return false;
		}
		if (characterSwingComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		if (characterSwingComponent.SwingConfig == null)
		{
			SwingConfig = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SwingConfig), "SwingConfig"))
		{
			return false;
		}
		if (characterSwingComponent.AnimInstance == null)
		{
			AnimInstance = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AnimInstance), "AnimInstance"))
		{
			return false;
		}
		if (characterSwingComponent.SwingMontage == null)
		{
			SwingMontage = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SwingMontage), "SwingMontage"))
		{
			return false;
		}
		if (characterSwingComponent.SwingAnimInstance == null)
		{
			SwingAnimInstance = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SwingAnimInstance), "SwingAnimInstance"))
		{
			return false;
		}
		IsSwinging = characterSwingComponent.IsSwinging;
		IsStartSwing = characterSwingComponent.IsStartSwing;
		SwingState = characterSwingComponent.SwingState;
		Immediately = characterSwingComponent.Immediately;
		LastEndSwingTime = characterSwingComponent.LastEndSwingTime;
		return true;
	}
}
