using System;
using System.Collections.Generic;
using CSharpScript.Game.Utils;
using UnrealEngine;

public class PatrolMoveLogic
{
	private const int WHILE_UPDATE_MOVE_POINT_COUNT = 2;

	private const float RESET_LOCATION_TOLERANCE = 10f;

	private static readonly int LevitationPitchTrackingTagId = GameplayTagDefine.EGameplayTagId["GameplayCue.Monster.Common.俯仰角追踪开启"];

	protected Entity? Entity;

	private CharacterActorComponent? ActorComp;

	private CharacterAnimationComponent? AnimComp;

	private BaseUnifiedStateComponent? StateComp;

	private BaseTagComponent? TagComp;

	private bool IsFly;

	private float TurnSpeed;

	private float Distance;

	private readonly Vector CacheVector = Vector.Create();

	private readonly Vector CacheVector2 = Vector.Create();

	private readonly Quat CacheQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private float CurrentDistance;

	private readonly Vector DirectionVector = Vector.Create();

	private readonly Vector CurrentToTargetVector = Vector.Create();

	private readonly Vector LastPatrolPoint = Vector.Create(0.0, 0.0, 0.0);

	private int PreviousIndex;

	private int CurrentIndex;

	private Vector CurrentToLocation = Vector.Create();

	private readonly List<Vector> MovePoint = new List<Vector>();

	public void Init(Entity entity)
	{
		Entity = entity;
		ActorComp = entity.CheckGetComponent<CharacterActorComponent>();
		AnimComp = entity.CheckGetComponent<CharacterAnimationComponent>();
		StateComp = entity.GetComponent<BaseUnifiedStateComponent>();
		TagComp = entity.GetComponent<BaseTagComponent>();
	}

	public Vector? GetMovePoint(int index)
	{
		if (index >= 0 && index < MovePoint.Count)
		{
			return MovePoint[index];
		}
		return null;
	}

	public void UpdateMovePath(List<Vector> path, bool fly, float turnSpeed, float distance)
	{
		MovePoint.Clear();
		MovePoint.AddRange(path);
		Distance = distance;
		IsFly = fly;
		TurnSpeed = turnSpeed;
		CurrentIndex = 0;
		UpdateMovePoint(1);
	}

	public void StopMove()
	{
		MovePoint.Clear();
		PreviousIndex = 0;
		CurrentIndex = 0;
	}

	public bool UpdateMove(float deltaSeconds)
	{
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		if (GetMovePoint(CurrentIndex) == null)
		{
			StopMove();
			return false;
		}
		if (GlobalData.IsPlayInEditor && MoveToLocationController.DebugDraw)
		{
			DrawDebug();
		}
		UpdateCurrentTargetVector();
		int num = 0;
		while (CheckExceedTargetPoint() && num < 2)
		{
			num++;
			if (CurrentIndex == MovePoint.Count - 1)
			{
				return false;
			}
			UpdateMovePoint(CurrentIndex + 1);
		}
		DirectionVector.Normalize(9.99999993922529E-09);
		BaseUnifiedStateComponent? stateComp = StateComp;
		if (stateComp != null && stateComp.PositionState == ECharPositionState.Climb)
		{
			CacheQuat.DeepCopy(ActorComp.ActorQuatProxy);
			CacheQuat.Inverse(CacheQuat);
			CacheQuat.RotateVector(DirectionVector, DirectionVector);
			float num2 = (float)DirectionVector.X;
			DirectionVector.X = DirectionVector.Z;
			DirectionVector.Z = num2;
			ActorComp.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(DirectionVector), clearGravityDirect: false, EInputDirectSpace.Relative);
			return true;
		}
		CharacterActorComponent actorComp = ActorComp;
		actorComp.SetOverrideTurnSpeed(TurnSpeed);
		if (IsFly)
		{
			BaseTagComponent? tagComp = TagComp;
			if (tagComp != null && tagComp.HasTag(LevitationPitchTrackingTagId))
			{
				ComposeFlyingInputDirection(actorComp.ActorForwardProxy, DirectionVector, actorComp.ActorGravityDirectProxy, CacheVector);
				actorComp.SetInputDirectByNumber(CacheVector.X, CacheVector.Y, CacheVector.Z);
			}
			else
			{
				actorComp.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(actorComp.ActorForwardProxy));
			}
		}
		else
		{
			actorComp.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(DirectionVector));
		}
		AiControllerLibrary.TurnToDirect(actorComp, DirectionVector, TurnSpeed, IsFly);
		return true;
	}

	private static void ComposeFlyingInputDirection(Vector actorForward, Vector targetDirection, Vector gravityDirection, Vector output)
	{
		double num = MathUtils.Instance.Clamp(GravityUtils.Instance.GetZnInGravity(gravityDirection, targetDirection), -1.0, 1.0);
		double num2 = Math.Sqrt(Math.Max(0.0, 1.0 - num * num));
		output.DeepCopy(actorForward);
		GravityUtils.Instance.SetZnInGravity(gravityDirection, output, 0.0);
		if (!output.Normalize(9.99999993922529E-09))
		{
			output.DeepCopy(targetDirection);
			GravityUtils.Instance.SetZnInGravity(gravityDirection, output, 0.0);
			output.Normalize(9.99999993922529E-09);
		}
		output.MultiplyEqual(num2);
		GravityUtils.Instance.SetZnInGravity(gravityDirection, output, num);
	}

	private void UpdateMovePoint(int newIndex)
	{
		PreviousIndex = CurrentIndex;
		CurrentIndex = newIndex;
		CurrentToLocation = MovePoint[CurrentIndex];
		UpdateCurrentTargetVector();
	}

	private void UpdateCurrentTargetVector()
	{
		DirectionVector.DeepCopy(CurrentToLocation);
		DirectionVector.SubtractionEqual(ActorComp.ActorLocationProxy);
		CurrentToTargetVector.DeepCopy(DirectionVector);
		BaseUnifiedStateComponent? stateComp = StateComp;
		if (stateComp != null && stateComp.PositionState == ECharPositionState.Climb)
		{
			CacheVector.DeepCopy(DirectionVector);
			float num = (float)CacheVector.DotProduct(ActorComp.ActorForwardProxy);
			CacheVector.DeepCopy(ActorComp.ActorForwardProxy);
			CacheVector.MultiplyEqual((double)num);
			CacheVector.UnaryNegation(CacheVector);
			CacheVector.AdditionEqual(DirectionVector);
			DirectionVector.DeepCopy(CacheVector);
		}
		else if (!IsFly)
		{
			DirectionVector.Z = 0.0;
		}
		CurrentDistance = (float)(IsFly ? CurrentToTargetVector.Size() : CurrentToTargetVector.Size2D());
	}

	private bool CheckExceedTargetPoint()
	{
		if (PreviousIndex == CurrentIndex || CurrentDistance <= Distance)
		{
			ResetActorLocation();
			return true;
		}
		CurrentToLocation.Subtraction(MovePoint[PreviousIndex], CacheVector);
		GravityUtils.Instance.SetZnInGravityForActor(ActorComp, CacheVector, 0.0);
		CacheVector2.DeepCopy(CurrentToTargetVector);
		GravityUtils.Instance.SetZnInGravityForActor(ActorComp, CacheVector2, 0.0);
		float num = (float)CacheVector2.DotProduct(CacheVector);
		if (num < 0f || CurrentDistance < Distance)
		{
			ResetActorLocation();
		}
		if (!(num < 0f))
		{
			return CurrentDistance < Distance;
		}
		return true;
	}

	private void ResetActorLocation()
	{
		LastPatrolPoint.DeepCopy(CurrentToLocation);
	}

	public bool ResetLastPointCondition()
	{
		if (LastPatrolPoint.Size() < 1.0)
		{
			return false;
		}
		if (Vector.Dist2D(LastPatrolPoint, ActorComp.ActorLocationProxy) < (double)(Distance + 10f))
		{
			LastPatrolPoint.Set(0.0, 0.0, 0.0);
			return false;
		}
		return true;
	}

	public void ResetLastPatrolPoint(float deltaSeconds)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		CharacterAnimationComponent? animComp = AnimComp;
		if (animComp != null)
		{
			UAnimInstance? mainAnimInstance = animComp.MainAnimInstance;
			if (mainAnimInstance != null)
			{
				mainAnimInstance.ConsumeExtractedRootMotion(1f);
			}
		}
		ActorComp.ClearInput();
		if (AnimComp != null && Entity.GetTickInterval() > 1)
		{
			FTransformDouble meshTransform = AnimComp.GetMeshTransform();
			SetLocationAndRotation();
			AnimComp.SetModelBuffer(meshTransform, deltaSeconds * 1000f * CharacterModel.Instance.InverseSelfCenteredTimeDilation);
		}
		else
		{
			SetLocationAndRotation();
		}
		LastPatrolPoint.Set(0.0, 0.0, 0.0);
	}

	private void SetLocationAndRotation()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (IsFly)
		{
			ActorComp.SetActorLocation(LastPatrolPoint.ToUeVector(false), "拉回目标点设置坐标", sweep: false);
		}
		else if (!ActorComp.FixBornLocation("拉回目标点地面修正", showLog: true, LastPatrolPoint, bUseTeleportTo: false, ignoreHalfHeight: true))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)Entity).Id);
			buffer[1] = ("PbDataId", ActorComp.CreatureData.GetPbDataId());
			buffer[2] = ("LastPatrolPoint", LastPatrolPoint);
			buffer[3] = ("ActorLocation", ActorComp.ActorLocationProxy);
			instance.Warn((ELogModule)97, (ELogAuthor)43, "未能检测到地面，没设置拉回目标点", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private void DrawDebug()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (MovePoint.Count != 0 && GlobalData.IsPlayInEditor)
		{
			for (int num = MovePoint.Count - 1; num > -1; num--)
			{
				Vector val = MovePoint[num];
				UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, val.ToUeVector(false), 35f, 10, (Nullable)((num == CurrentIndex) ? ColorUtils.LinearRed : ColorUtils.LinearGreen), 1f, 0f);
			}
		}
	}

	public void ForceSetToLastPatrolPoint(Vector targetLocation, float deltaSeconds)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		LastPatrolPoint.DeepCopy(targetLocation);
		CharacterAnimationComponent? animComp = AnimComp;
		if (animComp != null)
		{
			UAnimInstance? mainAnimInstance = animComp.MainAnimInstance;
			if (mainAnimInstance != null)
			{
				mainAnimInstance.ConsumeExtractedRootMotion(1f);
			}
		}
		ActorComp.ClearInput();
		if (AnimComp != null && Entity.GetTickInterval() > 1)
		{
			FTransformDouble meshTransform = AnimComp.GetMeshTransform();
			SetLocationAndRotation();
			AnimComp.SetModelBuffer(meshTransform, deltaSeconds * 1000f * CharacterModel.Instance.InverseSelfCenteredTimeDilation);
		}
		else
		{
			SetLocationAndRotation();
		}
		LastPatrolPoint.Set(0.0, 0.0, 0.0);
	}
}
