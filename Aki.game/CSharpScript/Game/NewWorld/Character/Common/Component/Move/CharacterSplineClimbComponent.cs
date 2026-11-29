using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Level.SplineClimb;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Utils;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move;

public class CharacterSplineClimbComponent : EntityComponent
{
	private CharacterActorComponent? ActorComp;

	private CharacterAnimationComponent? AnimComp;

	private CharacterClimbComponent? ClimbComp;

	private BaseTagComponent? TagComp;

	private CharacterMoveComponent? MoveComp;

	private Action<bool>? EndCallback;

	private SplineRuntime? SplineRuntime;

	private readonly Vector TraceDirection = Vector.Create();

	private UKuroAnimInstanceRole? AnimInstance;

	private float FastClimbMix;

	private float SmoothedSpeed;

	private UTraceSphereElement? TraceElement;

	private bool InSplineClimb;

	private int DisableClimbHandle;

	private bool StateChangeExit;

	private bool EventAdded;

	[StaticVariableRuleIgnore]
	private static SplineClimbParams? CommonParams;

	private readonly Transform TargetTransform = Transform.Create();

	private readonly Vector MoveOffset = Vector.Create();

	private readonly Vector TargetLocation = Vector.Create();

	private readonly Rotator TargetRotator = Rotator.Create();

	private readonly Transform TempTransform = Transform.Create();

	private readonly Vector TempVector = Vector.Create();

	private readonly Vector TempVector2 = Vector.Create();

	private readonly Vector TempVector3 = Vector.Create();

	private readonly Quat TempQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private SplineClimbParams Params
	{
		get
		{
			if (CommonParams == null)
			{
				CommonParams = LoadCommonParams();
			}
			return CommonParams;
		}
	}

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.CheckGetComponent<CharacterActorComponent>();
		AnimComp = ((EntityComponent)this).Entity.CheckGetComponent<CharacterAnimationComponent>();
		TagComp = ((EntityComponent)this).Entity.CheckGetComponent<BaseTagComponent>();
		MoveComp = ((EntityComponent)this).Entity.CheckGetComponent<CharacterMoveComponent>();
		ClimbComp = ((EntityComponent)this).Entity.GetComponent<CharacterClimbComponent>();
		UAnimInstance? obj = AnimComp?.MainAnimInstance;
		AnimInstance = (UKuroAnimInstanceRole?)(object)((obj is UKuroAnimInstanceRole) ? obj : null);
		return true;
	}

	protected override bool OnEnd()
	{
		RemoveEvents();
		return true;
	}

	protected override void OnTick(float delta)
	{
		if (StateChangeExit)
		{
			ExitSplineClimb("位置状态改变", tryChangeState: true, jumpExit: false);
			StateChangeExit = false;
		}
	}

	public void EnterSplineClimb(USplineComponent splineAsset, Vector traceDirection, Action<bool> callback)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (InSplineClimb)
		{
			ExitSplineClimb("重复进入", tryChangeState: false);
		}
		TraceDirection.DeepCopy(traceDirection);
		InitSplineRuntime(splineAsset);
		SetInitialLocation();
		FastClimbMix = 0f;
		SmoothedSpeed = 500f;
		ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)6,
			CustomMode = 13,
			Context = "[CharacterSplineClimbComponent.EnterSplineClimb]"
		});
		foreach (int tag in Params.Tags)
		{
			TagComp?.AddTag(tag);
		}
		AddEvents();
		Entity entity = ((EntityComponent)this).Entity;
		((entity != null) ? entity.GetComponent<BaseSkillComponent>() : null)?.StopAllSkills("开始样条跑墙");
		EventSystem.Instance.Emit(EEventName.ForceReleaseInput, "[CharacterSplineClimbComponent] 开始样条跑墙");
		EndCallback = callback;
		InSplineClimb = true;
		if (GlobalData.IsPlayInEditor)
		{
			LoadCommonParams();
		}
		if (IsFirstPerson())
		{
			MoveComp?.SetLockedRotation(@lock: false);
		}
		if (ClimbComp != null)
		{
			DisableClimbHandle = ((EntityComponent)ClimbComp).Disable("样条跑墙开始");
		}
		TargetLocation.DeepCopy(ActorComp.ActorLocationProxy);
		SplineRuntime splineRuntime = SplineRuntime;
		float splineLength = splineRuntime.SourceSpline.GetSplineLength();
		if (!BuildWallSpline(splineRuntime.SourceSpline, splineRuntime.WallSpline, splineRuntime.DistanceInSource, splineLength, TraceDirection, ActorComp.ActorLocationProxy))
		{
			ExitSplineClimb("无法投影");
			return;
		}
		splineRuntime.DistanceInSource = splineLength;
		splineRuntime.DistanceInWallSpline = 0f;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray6<(string, object)> buffer = default;
		buffer[0] = ("SourceLength", splineLength);
		buffer[1] = ("DistanceInSource", splineRuntime.DistanceInSource);
		ref(string, object) reference = ref buffer[2];
		USplineComponent? sourceSplineUe = splineRuntime.SourceSplineUe;
		reference = ("SourceLengthUe", (sourceSplineUe != null) ? new float?(sourceSplineUe.GetSplineLength()) : ((float?)null));
		buffer[3] = ("WallSplineLength", splineRuntime.WallSpline.GetSplineLength());
		buffer[4] = ("SplineLocation", splineRuntime.SourceSpline.SplineTransform.GetLocation());
		buffer[5] = ("ActorLocation", ActorComp.ActorLocationProxy);
		instance.Info((ELogModule)85, (ELogAuthor)83, "开始样条跑墙", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void ExitSplineClimb(string reason, bool tryChangeState = true, bool jumpExit = true)
	{
		RemoveEvents();
		if (ClimbComp != null)
		{
			((EntityComponent)ClimbComp).Enable((int?)DisableClimbHandle, "样条跑墙结束");
			DisableClimbHandle = 0;
		}
		ECharPositionState positionState = ((EntityComponent)this).Entity.GetComponent<CharacterUnifiedStateComponent>().PositionState;
		bool flag = !jumpExit || IsFirstPerson() || ClimbComp == null;
		bool num = (tryChangeState & flag) && (positionState == ECharPositionState.Air || positionState == ECharPositionState.Climb);
		bool flag2 = tryChangeState && positionState == ECharPositionState.Climb;
		if (num)
		{
			FixCharacterExitRotation();
		}
		if (flag2)
		{
			OnExitSplineClimbState(flag || ClimbComp == null);
		}
		foreach (int tag in Params.Tags)
		{
			TagComp?.RemoveTag(tag);
		}
		InSplineClimb = false;
		StateChangeExit = false;
		if (IsFirstPerson())
		{
			MoveComp?.SetLockedRotation(@lock: true);
		}
		EndCallback?.Invoke(obj: true);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray7<(string, object)> buffer = default;
		buffer[0] = ("reason", reason);
		buffer[1] = ("DistanceInSource", SplineRuntime?.DistanceInSource);
		ref(string, object) reference = ref buffer[2];
		SplineRuntime? splineRuntime = SplineRuntime;
		float? num2;
		if (splineRuntime == null)
		{
			num2 = null;
		}
		else
		{
			SplineCurve wallSpline = splineRuntime.WallSpline;
			num2 = ((wallSpline != null) ? new float?(wallSpline.GetSplineLength()) : ((float?)null));
		}
		reference = ("WallSplineLength", num2);
		buffer[3] = ("DistanceOnWall", SplineRuntime?.DistanceInWallSpline);
		buffer[4] = ("bChangeState", flag2);
		buffer[5] = ("bToFall", flag);
		buffer[6] = ("hasClimbComp", ClimbComp != null);
		instance.Info((ELogModule)85, (ELogAuthor)83, "退出样条跑墙", (ReadOnlySpan<(string, object)>)buffer);
	}

	private void OnExitSplineClimbState(bool falling)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (falling)
		{
			ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
			{
				Mode = (EMovementMode)3,
				Context = "[CharacterSplineClimbComponent.OnExitClimb] Falling"
			});
		}
		else
		{
			ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
			{
				Mode = (EMovementMode)6,
				CustomMode = 0,
				Context = "[CharacterSplineClimbComponent.ExitSplineClimb]"
			});
			ClimbComp?.KickWallExit();
		}
	}

	private void FixCharacterExitRotation()
	{
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		if (GravityUtils.Instance.GetZnInGravityForActor(ActorComp, ActorComp.ActorVelocityProxy) > 0.0)
		{
			TempVector.DeepCopy(ActorComp.ActorVelocityProxy);
			GravityUtils.Instance.ConvertToPlanarVectorForActor(ActorComp, TempVector);
			MoveComp.SetForceSpeed((IVector)(object)TempVector);
		}
		Vector tempVector = TempVector;
		tempVector.DeepCopy(MoveOffset);
		SplineCurve val = SplineRuntime?.WallSpline;
		if (val != null)
		{
			float splineLength = val.GetSplineLength();
			val.GetDirectionAtDistanceAlongSpline(splineLength - 1f, (ESplineCoordinateSpace)1, tempVector);
		}
		double num = Vector.DotProduct(tempVector, MoveComp.GravityUp);
		Vector tempVector2 = TempVector2;
		MoveComp.GravityUp.Multiply(num, tempVector2);
		tempVector.SubtractionEqual(tempVector2);
		if (!tempVector.IsNearlyZero(9.999999747378752E-05))
		{
			MathUtils.Instance.LookRotationUpFirst(tempVector, MoveComp.GravityUp, (object)TempQuat);
			FTransformDouble actorTransform = ActorComp.ActorTransform;
			FQuat val2 = TempQuat.ToUeQuat();
			actorTransform.SetRotation(ref val2);
			if (ClimbComp != null)
			{
				ClimbComp.SetCharacterTransformAndBuffer(actorTransform, 300f);
			}
			else
			{
				SetCharacterTransformWithBuffer(actorTransform, 300f);
			}
		}
	}

	private void SetCharacterTransformWithBuffer(FTransformDouble newTransform, float smoothTime, bool sweep = true)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		CharacterAnimationComponent? animComp = AnimComp;
		if (animComp != null && ((EntityComponent)animComp).Valid)
		{
			AnimComp.SetTransformWithModelBuffer(newTransform, smoothTime, null, sweep);
		}
		else
		{
			ActorComp.SetActorTransform(newTransform, "[SplineClimb] SetCharacterTransformWithBuffer", sweep);
		}
	}

	private void InitSplineRuntime(USplineComponent splineAsset)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		SplineRuntime = new SplineRuntime();
		SplineRuntime.SourceSplineUe = splineAsset;
		SplineCurve sourceSpline = SplineRuntime.SourceSpline;
		sourceSpline.Init(splineAsset.SplineCurves.Position, splineAsset.SplineCurves.ReparamTable.Points, splineAsset.SplineCurves.Rotation, splineAsset.SplineCurves.Scale);
		sourceSpline.SetSplineTransform(Transform.Create((ITransform)(object)((USceneComponent)splineAsset).D_K2_GetComponentToWorld()), false);
	}

	private void SetInitialLocation()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		USplineComponent? sourceSplineUe = SplineRuntime.SourceSplineUe;
		FVectorDouble actorLocation = ActorComp.ActorLocation;
		float num = sourceSplineUe.D_FindInputKeyClosestToWorldLocationInGravity(ref actorLocation, ActorComp.ActorGravityDirectProxy.ToUeVectorOld(), 800f);
		float distanceAlongSplineAtSplineInputKey = SplineRuntime.SourceSplineUe.GetDistanceAlongSplineAtSplineInputKey(num);
		SplineRuntime.DistanceInSource = distanceAlongSplineAtSplineInputKey;
	}

	private void AddEvents()
	{
		if (!EventAdded)
		{
			EventSystem.Instance.Add<bool>(EEventName.TeleportStart, OnTeleportStart);
			EventSystem.Instance.Add<int, int, bool>(EEventName.CharUseSkill, OnUseSkill);
			EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.CustomMoveSplineClimb, (Delegate)new Action<float>(ReceiveSplineClimbEvent));
			EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.CharOnRoleDeadTargetSelf, OnRoleDead);
			EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.CharOnPositionStateChanged, (Delegate)new Action<ECharPositionState, ECharPositionState>(OnPositionStateChange));
			EventAdded = true;
		}
	}

	private void RemoveEvents()
	{
		if (EventAdded)
		{
			EventSystem.Instance.Remove<bool>(EEventName.TeleportStart, OnTeleportStart);
			EventSystem.Instance.Remove<int, int, bool>(EEventName.CharUseSkill, OnUseSkill);
			EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CustomMoveSplineClimb, (Delegate)new Action<float>(ReceiveSplineClimbEvent));
			EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.CharOnRoleDeadTargetSelf, OnRoleDead);
			EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CharOnPositionStateChanged, (Delegate)new Action<ECharPositionState, ECharPositionState>(OnPositionStateChange));
			EventAdded = false;
		}
	}

	private void ReceiveSplineClimbEvent(float deltaTime)
	{
		MoveToTarget(deltaTime);
	}

	private void OnTeleportStart(bool _)
	{
		ExitSplineClimb("OnTeleportStart", tryChangeState: true, jumpExit: false);
	}

	private void OnRoleDead()
	{
		ExitSplineClimb("OnRoleDead", tryChangeState: true, jumpExit: false);
	}

	private void OnUseSkill(int charId, int skillId, bool isAutonomousProxy)
	{
		bool flag = Params?.InterruptSkills.Contains(skillId) ?? false;
		if (charId == ((ObjectBase)((EntityComponent)this).Entity).Id && flag)
		{
			ExitSplineClimb("使用技能" + skillId, tryChangeState: true, jumpExit: false);
		}
	}

	private void OnPositionStateChange(ECharPositionState oldPositionState, ECharPositionState newPositionState)
	{
		StateChangeExit = newPositionState != ECharPositionState.Climb;
	}

	private void MoveToTarget(float deltaSeconds)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		SplineRuntime splineRuntime = SplineRuntime;
		if (InSplineClimb && splineRuntime != null)
		{
			float splineLength = splineRuntime.WallSpline.GetSplineLength();
			float num = Math.Max(0f, splineLength - 0.1f);
			if (splineRuntime.DistanceInWallSpline >= num)
			{
				ExitSplineClimb("样条结束");
				return;
			}
			splineRuntime.WallSpline.GetTransformAtDistanceAlongSpline(splineRuntime.DistanceInWallSpline, (ESplineCoordinateSpace)1, TargetTransform);
			FVector animRootMotionVelocity = MoveComp.CharacterMovement.AnimRootMotionVelocity;
			float num2 = animRootMotionVelocity.Size();
			UKuroAnimInstanceRole? animInstance = AnimInstance;
			float num3 = ((animInstance != null && ((UAnimInstance)animInstance).HasKuroRootMotionAnim()) ? num2 : 500f);
			float num4 = ((deltaSeconds > 0f) ? (1f - (float)Math.Exp((0f - deltaSeconds) / 0.2f)) : 1f);
			SmoothedSpeed += (num3 - SmoothedSpeed) * num4;
			float smoothedSpeed = SmoothedSpeed;
			splineRuntime.DistanceInWallSpline = Math.Min(splineRuntime.DistanceInWallSpline + smoothedSpeed * deltaSeconds, num);
			TargetLocation.DeepCopy(TargetTransform.GetLocation());
			TargetLocation.Subtraction(ActorComp.ActorLocationProxy, MoveOffset);
			ActorComp.AddActorWorldOffset(MoveOffset.ToUeVector(false), "[CharacterSplineClimbComponent] 沿样条跑墙");
			GetTargetRotator(TargetTransform, TargetRotator);
			MoveComp.SmoothCharacterRotation((IRotator)(object)TargetRotator, 800f, deltaSeconds, clearMeshRotationBuffer: false, "[SplineClimb] 沿样条跑墙");
			UpdateAnimParams(TargetTransform, deltaSeconds);
			AnimComp?.ConsumeRootMotion();
			ClimbComp?.SetLastSafeLocation(ActorComp.ActorLocationProxy);
		}
	}

	private void GetTargetRotator(Transform targetTransform, Rotator outRotator)
	{
		TempVector3.DeepCopy(ActorComp.ActorGravityDirectProxy);
		TempVector3.UnaryNegation(TempVector3);
		targetTransform.GetRotation().GetUpVector(TempVector2);
		TempVector2.UnaryNegation(TempVector2);
		if (IsFirstPerson())
		{
			MathUtils.Instance.LookRotationUpFirst(TempVector2, TempVector3, (object)outRotator);
		}
		else
		{
			MathUtils.Instance.LookRotationForwardFirst(TempVector2, TempVector3, (object)outRotator);
		}
	}

	private bool BuildWallSpline(SplineCurve sourceSpline, SplineCurve wallSpline, double startDistance, double endDistance, Vector direction, Vector? prependLocation = null)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected Obj, but got Unknown
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Expected Obj, but got Unknown
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Expected Obj, but got Unknown
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Unknown result type (might be due to invalid IL or missing references)
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		List<InterpCurvePointVector> list = new List<InterpCurvePointVector>();
		List<InterpCurvePointQuat> list2 = new List<InterpCurvePointQuat>();
		if (prependLocation != null)
		{
			InterpCurvePointVector val = new InterpCurvePointVector((EInterpCurveMode)0);
			((ICurvePoint<Vector>)(object)val).OutVal.DeepCopy(prependLocation);
			Vector tempVector = TempVector;
			sourceSpline.GetDirectionAtDistanceAlongSpline((float)Math.Min(startDistance, (double)sourceSpline.GetSplineLength() - 0.1), (ESplineCoordinateSpace)1, tempVector);
			Vector tempVector2 = TempVector2;
			tempVector2.DeepCopy(ActorComp.ActorGravityDirectProxy);
			tempVector2.UnaryNegation(tempVector2);
			InterpCurvePointQuat val2 = new InterpCurvePointQuat((EInterpCurveMode)0);
			MathUtils.Instance.LookRotationUpFirst(tempVector, tempVector2, (object)((ICurvePoint<Quat>)(object)val2).OutVal);
			((ICurvePoint<Quat>)(object)val2).LeaveTangent.DeepCopy(((ICurvePoint<Quat>)(object)val2).OutVal);
			((ICurvePoint<Quat>)(object)val2).ArriveTangent.DeepCopy(((ICurvePoint<Quat>)(object)val2).OutVal);
			list.Add(val);
			list2.Add(val2);
		}
		double num = sourceSpline.GetSplineLength();
		double num2 = endDistance - startDistance;
		if (num2 < 10.0)
		{
			wallSpline.InitPoints(list, (List<InterpCurvePointQuat>)null);
		}
		double sampleInterval = Params.SampleInterval;
		int num3 = (int)(num2 / sampleInterval);
		float num4 = ClimbComp?.GetClimbRadius() ?? 35f;
		double traceStartOffset = Params.TraceStartOffset;
		double traceLength = Params.TraceLength;
		double extraWallRadius = Params.ExtraWallRadius;
		for (int i = 0; i <= num3; i++)
		{
			double num5 = startDistance + (double)i * sampleInterval;
			float num6 = (float)Math.Min(num5, num - 0.1);
			Transform tempTransform = TempTransform;
			sourceSpline.GetTransformAtDistanceAlongSpline(num6, (ESplineCoordinateSpace)1, tempTransform);
			if (TraceElement == null)
			{
				TraceElement = CreateTraceElement();
			}
			TraceElement.Radius = num4;
			Vector tempVector3 = TempVector;
			direction.GetSafeNormal(tempVector3, 9.99999993922529E-09);
			tempVector3.MultiplyEqual(traceStartOffset);
			tempVector3.AdditionEqual(tempTransform.GetLocation());
			Vector tempVector4 = TempVector2;
			direction.GetSafeNormal(tempVector4, 9.99999993922529E-09);
			tempVector4.MultiplyEqual(traceLength);
			tempVector4.AdditionEqual(tempTransform.GetLocation());
			TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)TraceElement, (IVector)(object)tempVector3);
			TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)TraceElement, (IVector)(object)tempVector4);
			if (TraceElementCommon.Instance.SphereTrace(TraceElement, "CharacterSplineClimbComponent.BuildWallSpline") && ((UTraceBaseElement)TraceElement).HitResult != null)
			{
				Vector tempVector5 = TempVector;
				TraceElementCommon.Instance.GetImpactPoint(((UTraceBaseElement)TraceElement).HitResult, 0, (IVector)(object)tempVector5);
				Vector tempVector6 = TempVector2;
				TraceElementCommon.Instance.GetImpactNormal(((UTraceBaseElement)TraceElement).HitResult, 0, (IVector)(object)tempVector6);
				InterpCurvePointVector val3 = new InterpCurvePointVector((EInterpCurveMode)5);
				((ICurvePoint<Vector>)(object)val3).InVal = i;
				tempVector6.MultiplyEqual((double)num4 + extraWallRadius);
				tempVector5.AdditionEqual(tempVector6);
				tempVector6.Normalize(9.99999993922529E-09);
				((ICurvePoint<Vector>)(object)val3).OutVal.DeepCopy(tempVector5);
				Vector tempVector7 = TempVector;
				sourceSpline.GetDirectionAtDistanceAlongSpline(num6, (ESplineCoordinateSpace)1, tempVector7);
				InterpCurvePointQuat val4 = new InterpCurvePointQuat((EInterpCurveMode)0);
				((ICurvePoint<Quat>)(object)val4).InVal = i;
				MathUtils.Instance.LookRotationUpFirst(tempVector7, tempVector6, (object)((ICurvePoint<Quat>)(object)val4).OutVal);
				((ICurvePoint<Quat>)(object)val4).LeaveTangent.DeepCopy(((ICurvePoint<Quat>)(object)val4).OutVal);
				((ICurvePoint<Quat>)(object)val4).ArriveTangent.DeepCopy(((ICurvePoint<Quat>)(object)val4).OutVal);
				double num7 = Vector.DotProduct(tempVector7, tempVector6);
				tempVector6.MultiplyEqual(num7);
				tempVector7.SubtractionEqual(tempVector6);
				tempVector7.Normalize(9.99999993922529E-09);
				((ICurvePoint<Vector>)(object)val3).ArriveTangent.DeepCopy(tempVector7);
				((ICurvePoint<Vector>)(object)val3).LeaveTangent.DeepCopy(tempVector7);
				list.Add(val3);
				list2.Add(val4);
				if (GlobalData.IsPlayInEditor && Params.DebugDraw)
				{
					FVectorDouble val5 = ((ICurvePoint<Vector>)(object)val3).OutVal.ToUeVector(false);
					UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, val5, 5f, 12, (Nullable)ColorUtils.LinearYellow, 5f, 0f);
					FVectorDouble val6 = ((ICurvePoint<Vector>)(object)val3).ArriveTangent.ToUeVector(false);
					UWorld? world = GlobalData.World;
					FVectorDouble val7 = val5;
					FVectorDouble val8 = (ref val6) * 20.0;
					UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)world, val7, (ref val5) + (ref val8), ColorUtils.LinearRed, 5f, 0f);
					UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, tempTransform.GetLocation().ToUeVector(false), 2f, 12, (Nullable)ColorUtils.LinearBlue, 5f, 0f);
				}
			}
			else
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("distance", num5);
				buffer[1] = ("maxDistance", num);
				instance.Warn((ELogModule)85, (ELogAuthor)83, "[CharacterSplineClimbComponent] 未检测到墙壁", (ReadOnlySpan<(string, object)>)buffer);
			}
			if (num5 >= num)
			{
				break;
			}
		}
		wallSpline.InitPoints(list, list2);
		if (list.Count < 1)
		{
			return false;
		}
		return true;
	}

	private UTraceSphereElement CreateTraceElement()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		UTraceSphereElement val = new UTraceSphereElement
		{
			bIsSingle = true,
			bIgnoreSelf = true,
			WorldContextObject = (UObject)(object)ActorComp.Owner,
			Radius = 2f,
			bTraceComplex = false
		};
		((UTraceBaseElement)val).AddObjectTypeQuery(KuroObjectTypeQuery.WorldStatic);
		((UTraceBaseElement)val).AddObjectTypeQuery(KuroObjectTypeQuery.WorldStaticIgnoreBullet);
		return val;
	}

	private void UpdateAnimParams(Transform targetTransform, float deltaSeconds)
	{
		Quat rotation = targetTransform.GetRotation();
		Vector tempVector = TempVector;
		rotation.GetForwardVector(tempVector);
		double blendSpaceAxis = GetBlendSpaceAxis(tempVector);
		FastClimbMix = (float)MathUtils.Instance.InterpTo((double)FastClimbMix, blendSpaceAxis, (double)deltaSeconds, 4.0);
		AnimInstance.FastClimbMix = FastClimbMix;
	}

	private double GetBlendSpaceAxis(Vector moveDirection)
	{
		Vector actorRightProxy = ActorComp.ActorRightProxy;
		double num = Vector.DotProduct(moveDirection, actorRightProxy);
		if (0.0 - Vector.DotProduct(moveDirection, ActorComp.ActorGravityDirectProxy) < 0.0)
		{
			num = ((!(num < 0.0)) ? 1 : (-1));
		}
		return num;
	}

	private static SplineClimbParams LoadCommonParams()
	{
		string text = "/Game/Aki/Data/Level/SplineClimb/DA_SplineClimb_Common.DA_SplineClimb_Common";
		BP_SplineClimbConfig_C bP_SplineClimbConfig_C = ResourceSystem.Instance.Load<BP_SplineClimbConfig_C>(text, "js_undefined");
		if (bP_SplineClimbConfig_C == null || !((UnrealObject)bP_SplineClimbConfig_C).IsValid())
		{
			Log.Instance.Error((ELogModule)85, (ELogAuthor)83, "[CharacterSplineClimbComponent] 获取样条跑墙DA参数失败", new ReadOnlySpan<(string, object)>(("DaPath", (object)text)));
			return new SplineClimbParams();
		}
		return CommonParams = new SplineClimbParams(bP_SplineClimbConfig_C);
	}

	private bool IsFirstPerson()
	{
		if (TagComp != null)
		{
			return TagComp.HasTag(GameplayTagDefine.EGameplayTagId["功能.通用镜头.第一人称镜头"]);
		}
		return false;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterSplineClimbComponent characterSplineClimbComponent = (CharacterSplineClimbComponent)(object)componentTemplate;
		if (characterSplineClimbComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (characterSplineClimbComponent.AnimComp == null)
		{
			AnimComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AnimComp), "AnimComp"))
		{
			return false;
		}
		if (characterSplineClimbComponent.ClimbComp == null)
		{
			ClimbComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ClimbComp), "ClimbComp"))
		{
			return false;
		}
		if (characterSplineClimbComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		if (characterSplineClimbComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		if (characterSplineClimbComponent.EndCallback == null)
		{
			EndCallback = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)EndCallback), "EndCallback"))
		{
			return false;
		}
		if (characterSplineClimbComponent.SplineRuntime == null)
		{
			SplineRuntime = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SplineRuntime), "SplineRuntime"))
		{
			return false;
		}
		if (characterSplineClimbComponent.TraceDirection != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TraceDirection), "TraceDirection"))
		{
			return false;
		}
		if (characterSplineClimbComponent.AnimInstance == null)
		{
			AnimInstance = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AnimInstance), "AnimInstance"))
		{
			return false;
		}
		FastClimbMix = characterSplineClimbComponent.FastClimbMix;
		SmoothedSpeed = characterSplineClimbComponent.SmoothedSpeed;
		if (characterSplineClimbComponent.TraceElement == null)
		{
			TraceElement = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TraceElement), "TraceElement"))
		{
			return false;
		}
		InSplineClimb = characterSplineClimbComponent.InSplineClimb;
		DisableClimbHandle = characterSplineClimbComponent.DisableClimbHandle;
		StateChangeExit = characterSplineClimbComponent.StateChangeExit;
		EventAdded = characterSplineClimbComponent.EventAdded;
		if (characterSplineClimbComponent.TargetTransform != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TargetTransform), "TargetTransform"))
		{
			return false;
		}
		if (characterSplineClimbComponent.MoveOffset != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveOffset), "MoveOffset"))
		{
			return false;
		}
		if (characterSplineClimbComponent.TargetLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TargetLocation), "TargetLocation"))
		{
			return false;
		}
		if (characterSplineClimbComponent.TargetRotator != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TargetRotator), "TargetRotator"))
		{
			return false;
		}
		if (characterSplineClimbComponent.TempTransform != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempTransform), "TempTransform"))
		{
			return false;
		}
		if (characterSplineClimbComponent.TempVector != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempVector), "TempVector"))
		{
			return false;
		}
		if (characterSplineClimbComponent.TempVector2 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempVector2), "TempVector2"))
		{
			return false;
		}
		if (characterSplineClimbComponent.TempVector3 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempVector3), "TempVector3"))
		{
			return false;
		}
		if (characterSplineClimbComponent.TempQuat != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempQuat), "TempQuat"))
		{
			return false;
		}
		return true;
	}
}
