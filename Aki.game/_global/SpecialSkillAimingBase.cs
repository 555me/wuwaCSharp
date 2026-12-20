using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public abstract class SpecialSkillAimingBase : SpecialSkillBase
{
	private const string PROFILE_KEY = "SpecialSkillAimingBase_TraceDetectBlock";

	private const int VISIBILITY_TOLERANCE_FRAMES = 10;

	private const float DEFAULT_VISIBILITY_TOLERANCE_SECONDS = 0.1f;

	protected readonly int GapTime = 200;

	protected readonly int Distance = 5000;

	private CharacterActorComponent? ActorComp;

	private BaseTagComponent? TagComp;

	private ITagTask? TagTask;

	private bool EnableLockOn;

	private AimingLockOnInfo? LockOnTarget;

	private float TimeCount;

	private readonly Vector2D ScreenPos = new Vector2D();

	private readonly Vector TmpBoneLocation = Vector.Create();

	private readonly Vector TmpActorLocation = Vector.Create();

	private UTraceLineElement? AimingLineTrace;

	protected abstract int AimingTagId { get; }

	protected abstract EEventName SwitchLockTargetEventName { get; }

	protected SpecialSkillAimingBase(CharacterSpecialSkillComponent specialSkillComponent)
		: base(specialSkillComponent)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
	}

	public override void OnStart()
	{
		ActorComp = ((EntityComponent)SpecialSkillComponent).Entity.GetComponent<CharacterActorComponent>();
		TagComp = ((EntityComponent)SpecialSkillComponent).Entity.GetComponent<BaseTagComponent>();
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null && actorComp.IsAutonomousProxy)
		{
			LockOnTarget = new AimingLockOnInfo();
			TagTask = TagComp?.ListenForTagAddOrRemove(AimingTagId, (int tagId, bool tagExist) =>
			{
				OnAimingTagChanged(tagExist);
			});
			OnAimingTagChanged(TagComp.HasTag(AimingTagId));
		}
	}

	public override void OnEnd()
	{
		ClearLockOnTarget();
		TagTask?.EndTask();
		if (EnableLockOn)
		{
			EnableLockOn = false;
			OnAimingEnd();
		}
	}

	public override void OnTick(float delta)
	{
		if (EnableLockOn)
		{
			if (TimeCount == 0f)
			{
				LockOn();
			}
			TimeCount += delta;
			if (TimeCount > (float)GapTime)
			{
				TimeCount = 0f;
			}
		}
	}

	protected virtual void OnAimingStart()
	{
	}

	protected virtual void OnAimingEnd()
	{
		TimeCount = 0f;
	}

	protected abstract void DoOnTargetLocked(EntityHandle target, string socketName);

	protected abstract void DoOnTargetUnlocked(EntityHandle target, string socketName);

	protected abstract void LockOn();

	protected void OnTargetLocked(EntityHandle target, string socketName)
	{
		DoOnTargetLocked(target, socketName);
	}

	protected void OnTargetUnlocked(EntityHandle target, string socketName)
	{
		DoOnTargetUnlocked(target, socketName);
	}

	private void OnAimingTagChanged(bool tagExist)
	{
		if (EnableLockOn != tagExist)
		{
			ClearLockOnTarget();
			EnableLockOn = tagExist;
			TimeCount = 0f;
			if (tagExist)
			{
				OnAimingStart();
			}
			else
			{
				OnAimingEnd();
			}
		}
	}

	private void ClearLockOnTarget()
	{
		if (LockOnTarget?.Target != null)
		{
			OnTargetUnlocked(LockOnTarget.Target, LockOnTarget.SocketName);
			LockOnTarget.Reset();
			EventSystem.Instance.Emit<EntityHandle, string>(SwitchLockTargetEventName, null, "");
		}
	}

	protected void LockOnCircle(int distance, int radius)
	{
		LockOnShape(distance, (Vector2D screenPos) =>
		{
			double num = screenPos.Size();
			return (num > (double)radius) ? double.MaxValue : num;
		});
	}

	protected void LockOnRect(int distance, int halfWidth, int halfHeight)
	{
		LockOnShape(distance, (Vector2D screenPos) =>
		{
			double num = Math.Abs(screenPos.X);
			double num2 = Math.Abs(screenPos.Y);
			return (num > (double)halfWidth || num2 > (double)halfHeight) ? double.MaxValue : screenPos.Size();
		});
	}

	private void LockOnShape(int distance, Func<Vector2D, double> getShapeScore)
	{
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Invalid comparison between Unknown and I4
		float deltaTimeSeconds = Time.Instance.DeltaTimeSeconds;
		float visibilityToleranceSeconds = ((float.IsFinite(deltaTimeSeconds) && deltaTimeSeconds > 0f) ? (10f * deltaTimeSeconds) : 0.1f);
		List<EntityHandle> list = new List<EntityHandle>();
		CreatureModel.Instance.GetEntitiesInRange(distance, (EEntityTypeQuery)496, list);
		ECamp camp = ActorComp.Actor.Camp;
		AimingCandidate aimingCandidate = null;
		HashSet<EntityHandle> hashSet = new HashSet<EntityHandle>();
		foreach (EntityHandle item in list)
		{
			if (!LockOnUtils.IsValidLockOnTarget(item))
			{
				continue;
			}
			WorldEntity? entity = item.Entity;
			if (((entity != null) ? ((Entity)entity).GetComponent<CharacterBuffComponent>() : null) == null)
			{
				continue;
			}
			BaseCharacterComponent component = ((Entity)item.Entity).GetComponent<BaseCharacterComponent>();
			if (component == null || CampUtils.GetCampRelationship(component.Actor.Camp, camp) != ERelation.Enemy || (int)(((Entity)item.Entity).GetComponent<CreatureDataComponent>()?.GetEntityType()).GetValueOrDefault() != 2)
			{
				continue;
			}
			hashSet.Add(item);
			CharacterActorComponent component2 = ((Entity)item.Entity).GetComponent<CharacterActorComponent>();
			Dictionary<string, UPrimitiveComponent> dictionary = component2?.GetMapPartCollision();
			if (component2 != null && component2.LockOnParts.Count > 0)
			{
				foreach (KeyValuePair<string, LockOnPart> lockOnPart in component2.LockOnParts)
				{
					LockOnPart value = lockOnPart.Value;
					if (value.SoftLockValid)
					{
						AimingCandidate aimingCandidate2 = CheckLockOnPoint(item, "", value.BoneNameString, getShapeScore, visibilityToleranceSeconds);
						if (aimingCandidate2 != null && (aimingCandidate == null || aimingCandidate2.Score < aimingCandidate.Score))
						{
							aimingCandidate = aimingCandidate2;
						}
					}
				}
			}
			else if (dictionary != null && dictionary.Count > 0)
			{
				foreach (KeyValuePair<string, UPrimitiveComponent> item2 in dictionary)
				{
					string key = item2.Key;
					AimingCandidate aimingCandidate3 = CheckLockOnPoint(item, key, "", getShapeScore, visibilityToleranceSeconds);
					if (aimingCandidate3 != null && (aimingCandidate == null || aimingCandidate3.Score < aimingCandidate.Score))
					{
						aimingCandidate = aimingCandidate3;
					}
				}
			}
			else
			{
				AimingCandidate aimingCandidate4 = CheckLockOnPoint(item, "", "", getShapeScore, visibilityToleranceSeconds);
				if (aimingCandidate4 != null && (aimingCandidate == null || aimingCandidate4.Score < aimingCandidate.Score))
				{
					aimingCandidate = aimingCandidate4;
				}
			}
		}
		EntityHandle entityHandle = aimingCandidate?.Handle;
		string text = aimingCandidate?.SocketName ?? "";
		if (aimingCandidate != null)
		{
			TmpActorLocation.DeepCopy(ActorComp.ActorLocationProxy);
			AActor owner = ((Entity)aimingCandidate.Handle.Entity).GetComponent<BaseActorComponent>().Owner;
			AActor val = TraceDetectBlock(TmpActorLocation, aimingCandidate.TargetLocation, owner);
			if (val != null)
			{
				EntityHandle entityHandle2 = FindHandleByActor(val, hashSet);
				if (entityHandle2 != null)
				{
					entityHandle = entityHandle2;
					text = "";
				}
			}
		}
		if (entityHandle != LockOnTarget.Target || text != LockOnTarget.SocketName)
		{
			if (LockOnTarget.Target != null)
			{
				OnTargetUnlocked(LockOnTarget.Target, LockOnTarget.SocketName);
			}
			if (entityHandle != null)
			{
				OnTargetLocked(entityHandle, text);
			}
			LockOnTarget.Target = entityHandle;
			LockOnTarget.SocketName = text;
			EventSystem.Instance.Emit(SwitchLockTargetEventName, entityHandle, text);
		}
	}

	protected AimingCandidate? CheckLockOnPoint(EntityHandle handle, string partName, string socketName, Func<Vector2D, double> getShapeScore, float visibilityToleranceSeconds)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		Vector lockOnPointLocation = GetLockOnPointLocation(handle, partName, socketName);
		if (lockOnPointLocation == null)
		{
			return null;
		}
		if (!HudUnitUtils.PositionUtil.ProjectWorldToScreen(lockOnPointLocation.ToUeVector(false), ScreenPos))
		{
			return null;
		}
		double num = getShapeScore(ScreenPos);
		if (num == double.MaxValue)
		{
			return null;
		}
		WorldEntity? entity = handle.Entity;
		AActor val = ((entity == null) ? null : ((Entity)entity).GetComponent<BaseActorComponent>()?.Owner);
		if (val != null && ((UnrealObject)val).IsValid() && !val.WasRecentlyPassVisibilityTest(visibilityToleranceSeconds))
		{
			CombatLog instance = CombatLog.Instance;
			Entity entity2 = ((EntityComponent)SpecialSkillComponent).Entity;
			_003C_003Ey__InlineArray6<(string, object)> buffer = default;
			buffer[0] = ("Target", handle.Id);
			buffer[1] = ("Part", partName);
			buffer[2] = ("Socket", socketName);
			buffer[3] = ("ScreenX", ScreenPos.X);
			buffer[4] = ("ScreenY", ScreenPos.Y);
			buffer[5] = ("VisibilityTolerance", visibilityToleranceSeconds);
			instance.Warn(CombatLog.EDebugModule.Skill, entity2, "SpecialSkillAimingBase.CheckLockOnPoint - Target not recently pass visibility test", buffer);
			return null;
		}
		Vector targetLocation = Vector.Create((IVector)(object)lockOnPointLocation);
		return new AimingCandidate
		{
			Handle = handle,
			SocketName = socketName,
			Score = num,
			TargetLocation = targetLocation
		};
	}

	private AActor? TraceDetectBlock(Vector from, Vector to, AActor? targetActor)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		BaseTagComponent? tagComp = TagComp;
		if (tagComp != null && tagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.索敌无视遮挡"]))
		{
			return null;
		}
		if (AimingLineTrace == null)
		{
			AimingLineTrace = UE.NewObject<UTraceLineElement>((UnrealUObject)null, (string)null, (EObjectFlags)0);
			((UTraceBaseElement)AimingLineTrace).bIsSingle = true;
			((UTraceBaseElement)AimingLineTrace).bIgnoreSelf = true;
			((UTraceBaseElement)AimingLineTrace).AddObjectTypeQuery(KuroObjectTypeQuery.PawnMonster);
		}
		UTraceLineElement aimingLineTrace = AimingLineTrace;
		((UTraceBaseElement)aimingLineTrace).WorldContextObject = (UObject)(object)ActorComp.Owner;
		((UTraceBaseElement)aimingLineTrace).SetDrawDebugTrace((EDrawDebugTrace)1);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)aimingLineTrace, (IVector)(object)from);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)aimingLineTrace, (IVector)(object)to);
		if (!TraceElementCommon.Instance.LineTrace(aimingLineTrace, "SpecialSkillAimingBase_TraceDetectBlock") || !((UTraceBaseElement)aimingLineTrace).HitResult.bBlockingHit)
		{
			return null;
		}
		TWeakObjectPtr<AActor> val = ((UTraceBaseElement)aimingLineTrace).HitResult.Actors.Get(0);
		AActor val2 = CreatureModel.Instance.GetEntityActorByChildActor(TWeakObjectPtr<AActor>.op_Implicit(val)) ?? TWeakObjectPtr<AActor>.op_Implicit(val);
		if (val2 == targetActor)
		{
			return null;
		}
		return val2;
	}

	private EntityHandle? FindHandleByActor(AActor hitActor, HashSet<EntityHandle> validHandles)
	{
		foreach (EntityHandle validHandle in validHandles)
		{
			WorldEntity? entity = validHandle.Entity;
			if (((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null)?.Owner == hitActor)
			{
				return validHandle;
			}
		}
		return null;
	}

	private Vector? GetLockOnPointLocation(EntityHandle handle, string partName, string socketName)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(socketName))
		{
			GetBoneLocation(handle, socketName, TmpBoneLocation);
			return TmpBoneLocation;
		}
		if (!string.IsNullOrEmpty(partName))
		{
			WorldEntity? entity = handle.Entity;
			CharacterActorComponent characterActorComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
			if (characterActorComponent != null)
			{
				Vector tmpBoneLocation = TmpBoneLocation;
				FVectorDouble boneLocation = characterActorComponent.GetBoneLocation(partName);
				tmpBoneLocation.FromUeVector(ref boneLocation);
				return TmpBoneLocation;
			}
		}
		WorldEntity? entity2 = handle.Entity;
		return ((entity2 != null) ? ((Entity)entity2).GetComponent<BaseActorComponent>() : null)?.ActorLocationProxy;
	}

	protected void GetBoneLocation(EntityHandle target, string boneName, Vector @out)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (target.Entity == null)
		{
			@out.Reset();
			return;
		}
		Nullable targetSocketTransform = SkillUtils.GetTargetSocketTransform((Entity)(object)target.Entity, boneName, (ERelativeTransformSpace)0, "瞄准特殊技能", ESocketTransformDefault.BaseActor);
		if (targetSocketTransform.HasValue)
		{
			FTransformDouble value = targetSocketTransform.Value;
			FVectorDouble location = value.GetLocation();
			@out.FromUeVector(ref location);
		}
		else
		{
			@out.Reset();
		}
	}
}
