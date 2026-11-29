using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.Utils;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move.StrictSplineMove;

public sealed class StrictSplineMoveLogic : IMoveLogic, ISplineDistanceProvider
{
	private const string Context = "StrictSplineMove";

	private const double MaxStepDistance = 25.0;

	private const double MaxStepSeconds = 1.0 / 30.0;

	private const int MaxStepsPerTick = 256;

	private Entity Entity;

	private StrictSplineMoveConfig Config;

	private CharacterActorComponent Actor;

	private BaseMoveComponent Move;

	private BaseUnifiedStateComponent State;

	private CharacterAnimationComponent? Animation;

	private UeMovementTickManageComponent TickManager;

	private StrictSplineMovePath Path;

	private readonly Vector TargetLocation = Vector.Create();

	private readonly Vector FinalLocation = Vector.Create();

	private readonly Vector Direction = Vector.Create();

	private readonly Vector Up = Vector.Create();

	private readonly Vector Velocity = Vector.Create();

	private readonly Vector Scratch = Vector.Create();

	private readonly Rotator TargetRotation = Rotator.Create();

	private string InputLock = string.Empty;

	private int MovementTickDisableHandle;

	private int SegmentIndex;

	private double SegmentTime;

	private double PendingTime;

	private bool InitialPlacementPending = true;

	private double CurrentSplineDistance;

	private bool HasSplineDistance;

	public Action? OnStopped { get; set; }

	public bool IsRunning { get; private set; }

	public Vector CurrentToLocation => FinalLocation;

	public bool TryGetSplineDistance(int splineId, out double distance)
	{
		distance = CurrentSplineDistance;
		if (IsRunning && HasSplineDistance)
		{
			return Config.SplineId == splineId;
		}
		return false;
	}

	public void Init(Entity entity)
	{
		Entity = entity;
		Actor = entity.GetComponent<CharacterActorComponent>();
		Move = entity.GetComponent<BaseMoveComponent>();
		State = entity.GetComponent<BaseUnifiedStateComponent>();
		Animation = entity.GetComponent<CharacterAnimationComponent>();
		TickManager = entity.GetComponent<UeMovementTickManageComponent>();
	}

	public void Start(StrictSplineMoveConfig config, int handleId, Vector initialVelocity, Action onStopped)
	{
		Config = config;
		HasSplineDistance = false;
		OnStopped = onStopped;
		IsRunning = true;
		InputLock = "StrictSplineMove:" + handleId;
		StartInternal(initialVelocity);
	}

	private void StartInternal(Vector initialVelocity)
	{
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		bool flag = !Actor.IsMoveAutonomousProxy || ((AActor)Actor.Actor).GetAttachRootParentActor() != null;
		if (!flag)
		{
			EMovementTickMode tickMode = TickManager.TickMode;
			bool flag2 = ((tickMode == EMovementTickMode.None || tickMode == EMovementTickMode.UeUpdate) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			FailStart("当前实体控制权、附加状态或移动 Tick 模式不支持严格样条移动");
			return;
		}
		StrictSplineMovePath strictSplineMovePath = StrictSplineMovePath.Load(Config);
		if (strictSplineMovePath == null)
		{
			FailStart("样条配置无效，请检查样条点、曲线类型、位置和速度");
			return;
		}
		Path = strictSplineMovePath;
		Move.StopMove(isStop: false, "StrictSplineMove");
		MovementTickDisableHandle = ((EntityComponent)TickManager).Disable("StrictSplineMove");
		if (!Actor.IsRoleAndCtrlByMe)
		{
			Move.MoveController.EnableAutoSync();
		}
		Move.AddInputMovementLock(InputLock);
		Move.SetLockedRotation(@lock: true);
		Move.IsSpecialMove = true;
		DiscardExternalMovement(0f);
		Actor.ClearInput();
		Animation?.ConsumeRootMotion();
		Actor.Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)((!Config.IsFly) ? 1 : 5),
			Context = "StrictSplineMove"
		});
		if (!IsRunning)
		{
			return;
		}
		if (!Config.IsFly && Config.MoveState.HasValue)
		{
			State.SetMoveState(Config.MoveState.Value);
			if (!IsRunning)
			{
				return;
			}
		}
		float? moveSpeed = Config.MoveSpeed;
		if (moveSpeed.HasValue && moveSpeed.GetValueOrDefault() > 0f)
		{
			Move.SetMaxSpeed(Config.MoveSpeed.Value);
		}
		UCharacterMovementComponent characterMovement = Move.CharacterMovement;
		float num = (Config.IsFly ? characterMovement.MaxFlySpeed : characterMovement.MaxWalkSpeed);
		if (!Path.Build(Config, Actor, num, initialVelocity))
		{
			FailStart("无法构建样条移动路径，请检查移动速度和样条点配置");
			return;
		}
		Path.Curve.GetWorldLocationAtDistanceAlongSpline((Config.Direction == EStrictSplineMoveDirection.Forward) ? ((float)Path.Length) : 0f, FinalLocation);
		if (!Config.IsFly)
		{
			GravityUtils.Instance.AddZnInGravityForActor(Actor, FinalLocation, Actor.ScaledHalfHeight);
		}
		EventSystem.Instance.AddWithTarget(Entity, EEventName.CharOnRoleDeadTargetSelf, OnDead);
		EventSystem.Instance.Add(EEventName.ClearWorld, (Action)OnWorldClear);
		if (Actor.IsRoleAndCtrlByMe)
		{
			EventSystem.Instance.Add<bool>(EEventName.TeleportStart, OnTeleport);
			EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnBeforeChangeRole, OnBeforeChangeRole);
		}
	}

	public void UpdateMove(float deltaSeconds)
	{
		if (!IsRunning || WorldController.Instance.GetIsWorldOriginInUiMode())
		{
			return;
		}
		bool flag = !Actor.IsMoveAutonomousProxy || TickManager.TeleportLock || ((AActor)Actor.Actor).GetAttachRootParentActor() != null;
		if (!flag)
		{
			EMovementTickMode tickMode = TickManager.TickMode;
			bool flag2 = ((tickMode == EMovementTickMode.None || tickMode == EMovementTickMode.UeUpdate) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			MoveEnd(ELevelEventState.Failure);
			return;
		}
		Actor.LastActorLocation.DeepCopy(Actor.ActorLocationProxy);
		Actor.LastActorRotation.DeepCopy(Actor.ActorRotationProxy);
		float num = Entity.GetComponent<PawnTimeScaleComponent>()?.CurrentTimeScale ?? 1f;
		DiscardExternalMovement(deltaSeconds * num);
		Animation?.ConsumeRootMotion();
		if (!TickManager.Frozen && !(deltaSeconds <= 0f))
		{
			UpdateInternal(deltaSeconds);
		}
	}

	private void DiscardExternalMovement(float deltaSeconds)
	{
		Move.GetAndConsumeAddMove(deltaSeconds, Scratch, TargetRotation);
	}

	private void UpdateInternal(float deltaSeconds)
	{
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		if (InitialPlacementPending)
		{
			InitialPlacementPending = false;
			if (Path.InitialPointIndex >= 0)
			{
				Path.Curve.GetWorldLocationAtDistanceAlongSpline((float)Path.StartDistance, TargetLocation);
				Path.Curve.GetDirectionAtDistanceAlongSpline((float)Path.StartDistance, (ESplineCoordinateSpace)1, Direction);
				Direction.MultiplyEqual((double)((Config.Direction == EStrictSplineMoveDirection.Forward) ? 1 : (-1)));
				GetUp(Path.Curve, Path.StartDistance);
				Animation?.StopModelBuffer();
				ApplyLocation(0.0, 0f, teleport: true);
				if (!IsRunning)
				{
					return;
				}
				CurrentSplineDistance = Path.StartDistance;
				HasSplineDistance = true;
				NotifyPoint(Path.InitialPointIndex);
				if (!IsRunning)
				{
					return;
				}
			}
		}
		float num = Entity.GetComponent<PawnTimeScaleComponent>()?.CurrentTimeScale ?? 1f;
		PendingTime += deltaSeconds * num;
		int num2;
		if (Entity.GetTickInterval() > 1)
		{
			CharacterAnimationComponent? animation = Animation;
			if (animation != null && ((EntityComponent)animation).Valid)
			{
				num2 = (Actor.Owner.WasRecentlyRenderedOnScreen(0.2f) ? 1 : 0);
				goto IL_016a;
			}
		}
		num2 = 0;
		goto IL_016a;
		IL_016a:
		bool flag = (byte)num2 != 0;
		Nullable val = (flag ? new Nullable(Animation.GetMeshTransform()) : ((Nullable)null));
		bool flag2 = false;
		int num3 = 0;
		while (IsRunning && num3 < 256 && SegmentIndex < Path.Segments.Count)
		{
			StrictSplineMoveSegment strictSplineMoveSegment = Path.Segments[SegmentIndex];
			double duration = strictSplineMoveSegment.Duration;
			double num4 = Math.Max(0.0, duration - SegmentTime);
			if (PendingTime <= 0.0 && num4 > 0.0)
			{
				break;
			}
			double num5 = Math.Min(PendingTime, Math.Min(num4, Math.Min(1.0 / 30.0, 25.0 / Math.Max(1.0, Math.Max(strictSplineMoveSegment.StartSpeed, strictSplineMoveSegment.EndSpeed)))));
			double num6 = Math.Min(duration, SegmentTime + num5);
			double distance = StrictSplineMoveUtils.GetDistance(strictSplineMoveSegment.Length, strictSplineMoveSegment.StartSpeed, strictSplineMoveSegment.EndSpeed, num6);
			int direction = strictSplineMoveSegment.Direction;
			double num7 = strictSplineMoveSegment.StartDistance + (double)direction * distance;
			strictSplineMoveSegment.Curve.GetWorldLocationAtDistanceAlongSpline((float)num7, TargetLocation);
			strictSplineMoveSegment.Curve.GetDirectionAtDistanceAlongSpline((float)num7, (ESplineCoordinateSpace)1, Direction);
			GetUp(strictSplineMoveSegment.Curve, num7);
			Direction.MultiplyEqual((double)direction);
			double speed = StrictSplineMoveUtils.GetSpeed(strictSplineMoveSegment.StartSpeed, strictSplineMoveSegment.EndSpeed, num6, duration);
			ApplyLocation(speed, (float)num5);
			if (!IsRunning)
			{
				return;
			}
			flag2 = true;
			double num8 = Path.PointDistances[^1];
			HasSplineDistance = strictSplineMoveSegment.Curve == Path.Curve && num7 <= num8 + 0.01;
			if (HasSplineDistance)
			{
				CurrentSplineDistance = Math.Min(num7, num8);
			}
			SegmentTime = num6;
			PendingTime = Math.Max(0.0, PendingTime - num5);
			if (SegmentTime >= duration)
			{
				SegmentIndex++;
				SegmentTime = 0.0;
				if (strictSplineMoveSegment.PointIndex >= 0)
				{
					NotifyPoint(strictSplineMoveSegment.PointIndex);
				}
				if (!IsRunning)
				{
					return;
				}
				if (SegmentIndex >= Path.Segments.Count && Path.LoopStartSegmentIndex >= 0)
				{
					Path.ResetLoopSpeeds(speed);
					SegmentIndex = Path.LoopStartSegmentIndex;
				}
			}
			num3++;
		}
		if (IsRunning)
		{
			if (flag & flag2)
			{
				Animation.SetModelBuffer(val.Value, deltaSeconds * 1000f * CharacterModel.Instance.InverseSelfCenteredTimeDilation);
			}
			if (MoveToLocationController.DebugDraw && GlobalData.IsPlayInEditor)
			{
				DrawDebug();
			}
			if (SegmentIndex >= Path.Segments.Count)
			{
				MoveEnd(ELevelEventState.Success);
			}
		}
	}

	private void GetUp(SplineCurve curve, double splineDistance)
	{
		if (Config.FlyFacingMode == EStrictSplineFlyFacingMode.TangentWithRoll)
		{
			curve.GetUpVectorAtDistanceAlongSpline((float)splineDistance, (ESplineCoordinateSpace)1, Up);
		}
		else
		{
			Actor.ActorGravityDirectProxy.UnaryNegation(Up);
		}
	}

	private void ApplyLocation(double speed, float deltaSeconds, bool teleport = false)
	{
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		if (Config.IsFly)
		{
			TargetRotation.DeepCopy(Actor.ActorRotationProxy);
			Scratch.DeepCopy(Direction);
			if (Config.FlyFacingMode == EStrictSplineFlyFacingMode.TangentWithoutGravity || Config.FlyFacingMode == EStrictSplineFlyFacingMode.TangentWithRoll)
			{
				Vector.VectorPlaneProject(Direction, Up, Scratch);
			}
			if (!Scratch.IsNearlyZero(9.999999747378752E-05))
			{
				Scratch.Normalize(9.99999993922529E-09);
				if (Math.Abs(Scratch.DotProduct(Up)) > 0.999)
				{
					Scratch.CrossProduct(Actor.ActorRightProxy, Up);
				}
				MathUtils.Instance.LookRotationForwardFirst(Scratch, Up, (object)TargetRotation);
			}
			Actor.SetActorRotation(TargetRotation.ToUeRotator(), "StrictSplineMove", sweep: false);
		}
		else
		{
			GravityUtils.Instance.AddZnInGravityForActor(Actor, TargetLocation, Actor.ScaledHalfHeight);
		}
		if (teleport)
		{
			Actor.SetActorLocation(TargetLocation.ToUeVector(false), "StrictSplineMove", sweep: false);
		}
		else if (deltaSeconds > 0f)
		{
			TargetLocation.Subtraction(Actor.ActorLocationProxy, Scratch);
			Move.MoveCharacter(Scratch, deltaSeconds, "StrictSplineMove");
		}
		if (IsRunning)
		{
			if (teleport)
			{
				Actor.ResetAllCachedTime();
			}
			Direction.Multiply(speed, Velocity);
			Actor.SetActorVelocity(Velocity);
			Move.Speed = (float)speed;
			Move.IsMoving = speed > 0.0;
			Move.HasMoveInput = speed > 0.0;
		}
	}

	private void DrawDebug()
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		int num = 10;
		int num2 = 30;
		int num3 = 15;
		double[] pointDistances = Path.PointDistances;
		foreach (double num4 in pointDistances)
		{
			Path.Curve.GetWorldLocationAtDistanceAlongSpline((float)num4, Scratch);
			if (!Config.IsFly)
			{
				GravityUtils.Instance.AddZnInGravityForActor(Actor, Scratch, Actor.ScaledHalfHeight);
			}
			UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, Scratch.ToUeVector(false), (float)num2, num, (Nullable)ColorUtils.LinearWhite, 1f, 0f);
		}
		UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, Actor.ActorLocation, (float)num3, num, (Nullable)ColorUtils.LinearGreen, 3f, 0f);
	}

	private void NotifyPoint(int index)
	{
		Move.MoveController.PushMoveInfo();
		if (IsRunning)
		{
			Config.OnPointReached?.Invoke(index);
		}
	}

	public void MoveEnd(ELevelEventState result)
	{
		if (IsRunning)
		{
			Action<ELevelEventState>? callback = Config.Callback;
			StopMove();
			callback?.Invoke(result);
		}
	}

	public void StopMove()
	{
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		if (!IsRunning)
		{
			return;
		}
		IsRunning = false;
		HasSplineDistance = false;
		EventSystem.Instance.RemoveWithTarget(Entity, EEventName.CharOnRoleDeadTargetSelf, OnDead);
		EventSystem.Instance.Remove(EEventName.ClearWorld, (Action)OnWorldClear);
		EventSystem.Instance.Remove<bool>(EEventName.TeleportStart, OnTeleport);
		EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnBeforeChangeRole, OnBeforeChangeRole);
		if (MovementTickDisableHandle != 0)
		{
			if (!Actor.IsRoleAndCtrlByMe)
			{
				Move.MoveController.DisableAutoSync();
			}
			Move.RemoveInputMovementLock(InputLock);
			Move.IsSpecialMove = false;
			Move.SetLockedRotation(@lock: false);
			Move.Speed = 0f;
			Move.IsMoving = false;
			Move.HasMoveInput = false;
			if (((EntityComponent)Move).Valid)
			{
				DiscardExternalMovement(0f);
			}
			if (((EntityComponent)Actor).Valid && ((UnrealObject)Actor.Actor).IsValid())
			{
				Actor.ClearInput();
				Move.SetForceSpeed((IVector)(object)Vector.ZeroVectorProxy);
				if (Config.IsFly && Move.CharacterMovement.MovementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)5))
				{
					RestoreRotationToGravity();
				}
			}
			((EntityComponent)TickManager).Enable((int?)MovementTickDisableHandle, "StrictSplineMove");
			MovementTickDisableHandle = 0;
			if (((EntityComponent)Actor).Valid && ((UnrealObject)Actor.Actor).IsValid())
			{
				Actor.Actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = (EMovementMode)3,
					Context = "StrictSplineMove"
				});
			}
		}
		Action? onStopped = OnStopped;
		OnStopped = null;
		onStopped?.Invoke();
	}

	private void RestoreRotationToGravity()
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		Vector gravityUp = Move.GravityUp;
		Vector.VectorPlaneProject(Actor.ActorForwardProxy, gravityUp, Scratch);
		if (Scratch.IsNearlyZero(9.999999747378752E-05))
		{
			Actor.ActorRightProxy.CrossProduct(gravityUp, Scratch);
		}
		MathUtils.Instance.LookRotationForwardFirst(Scratch, gravityUp, (object)TargetRotation);
		Nullable val = Animation?.GetMeshTransform();
		Actor.SetActorRotation(TargetRotation.ToUeRotator(), "StrictSplineMove.ExitRotation", sweep: false);
		if (Animation != null && val.HasValue)
		{
			Animation.SetModelBuffer(val.Value, 100f);
		}
	}

	public void Dispose()
	{
		StopMove();
	}

	private void FailStart(string reason)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("EntityId", ((ObjectBase)Entity).Id);
		buffer[1] = ("SplineId", Config.SplineId);
		buffer[2] = ("Reason", reason);
		instance.Error((ELogModule)85, (ELogAuthor)43, "严格样条移动启动失败", (ReadOnlySpan<(string, object)>)buffer);
		MoveEnd(ELevelEventState.Failure);
	}

	private void OnDead()
	{
		MoveEnd(ELevelEventState.Failure);
	}

	private void OnWorldClear()
	{
		MoveEnd(ELevelEventState.Failure);
	}

	private void OnTeleport(bool _)
	{
		MoveEnd(ELevelEventState.Failure);
	}

	private void OnBeforeChangeRole(EntityHandle next, EntityHandle? previous)
	{
		if (previous?.Id == ((ObjectBase)Entity).Id && next.Id != ((ObjectBase)Entity).Id)
		{
			MoveEnd(ELevelEventState.Failure);
		}
	}
}
