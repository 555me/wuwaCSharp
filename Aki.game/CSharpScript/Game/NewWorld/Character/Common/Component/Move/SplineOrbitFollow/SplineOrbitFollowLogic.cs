using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.Utils;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move.SplineOrbitFollow;

public sealed class SplineOrbitFollowLogic : IMoveLogic
{
	private sealed class DebugState
	{
		internal bool HasPrevious;

		internal double PreviousDistance;

		internal float RefreshDelay;

		internal float LogCooldown;

		internal readonly Vector PreviousLocation = Vector.Create();

		internal readonly Vector PreviousDesiredLocation = Vector.Create();

		internal readonly Vector PreviousTargetLocation = Vector.Create();

		internal readonly Vector TargetLocation = Vector.Create();

		internal readonly Vector Center = Vector.Create();

		internal readonly Vector CircleCenter = Vector.Create();

		internal readonly Vector Right = Vector.Create();

		internal readonly Vector Point = Vector.Create();

		internal readonly Vector PreviousCircle = Vector.Create();

		internal readonly Vector PreviousCenter = Vector.Create();

		internal readonly Vector PreviousPoint = Vector.Create();

		internal readonly Vector Tangent = Vector.Create();

		internal readonly Vector Up = Vector.Create();

		internal readonly Vector StartCenter = Vector.Create();

		internal readonly Vector StartPoint = Vector.Create();

		internal readonly Vector StartTangent = Vector.Create();

		internal readonly Vector StartUp = Vector.Create();
	}

	private const string Context = "[SplineOrbit][Move]";

	private const double MaxFollowSpeed = 2000.0;

	private const double MaxFollowStepSeconds = 0.05;

	private Entity Entity;

	private CharacterActorComponent Actor;

	private BaseMoveComponent Move;

	private BaseActorComponent TargetActor;

	private BaseMoveComponent? TargetMove;

	private UeMovementTickManageComponent TickManager;

	private CharacterAnimationComponent? Animation;

	private BaseTagComponent? TagComponent;

	private List<int>? EscortTags;

	private SplineOrbitFollowConfig? Config;

	private SplineOrbitFollowPath? Path;

	private string InputLock = string.Empty;

	private int MovementTickDisableHandle;

	private bool SyncAcquired;

	private bool EventsRegistered;

	private bool HasAppliedMovementMode;

	private bool RestoreMovementModeOnStop = true;

	private int MoveHandle;

	private double CurrentSplineDistance;

	private int CurrentSplinePointIndex = -1;

	private readonly Vector Location = Vector.Create();

	private readonly Vector AppliedLocation = Vector.Create();

	private readonly Vector StepStartLocation = Vector.Create();

	private readonly Vector Tangent = Vector.Create();

	private readonly Vector Up = Vector.Create();

	private readonly Vector Scratch = Vector.Create();

	private readonly Vector Velocity = Vector.Create();

	private readonly Rotator Rotation = Rotator.Create();

	private DebugState? Debug;

	public Action? OnStopped { get; set; }

	public bool IsRunning { get; private set; }

	public Vector CurrentToLocation => Location;

	internal bool Prepare(Entity entity, SplineOrbitFollowConfig config)
	{
		Entity = entity;
		Config = config;
		Actor = entity.GetComponent<CharacterActorComponent>();
		Move = entity.GetComponent<BaseMoveComponent>();
		TickManager = entity.GetComponent<UeMovementTickManageComponent>();
		Animation = entity.GetComponent<CharacterAnimationComponent>();
		TagComponent = entity.GetComponent<BaseTagComponent>();
		Entity target = config.Target;
		TargetActor = ((target != null) ? target.GetComponent<BaseActorComponent>() : null);
		Entity target2 = config.Target;
		TargetMove = ((target2 != null) ? target2.GetComponent<BaseMoveComponent>() : null);
		if (entity == config.Target || !CanRun())
		{
			return FailPrepare("实体、控制权或跟随目标无效");
		}
		Path = SplineOrbitFollowPath.Load(config);
		if (Path == null || !Evaluate())
		{
			return FailPrepare("样条、伴飞点或目标进度无效");
		}
		return true;
	}

	internal bool Start(int handle, Action onStopped)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		if (!CanRun() || !Evaluate())
		{
			Dispose();
			return false;
		}
		MoveHandle = handle;
		InputLock = "[SplineOrbit][Move]:" + handle;
		OnStopped = onStopped;
		IsRunning = true;
		RegisterEvents();
		Move.StopMove(isStop: false, "[SplineOrbit][Move]");
		MovementTickDisableHandle = ((EntityComponent)TickManager).Disable("[SplineOrbit][Move]");
		Move.AddInputMovementLock(InputLock);
		Move.AddRotationLock(InputLock);
		Move.IsSpecialMove = true;
		if (!Actor.IsRoleAndCtrlByMe)
		{
			Move.MoveController.EnableAutoSync();
			SyncAcquired = true;
		}
		DiscardExternalMovement(0f);
		Actor.ClearInput(onlyMove: true, clearInputModel: false);
		Animation?.ConsumeRootMotion();
		HasAppliedMovementMode = true;
		Actor.Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = Config.MovementMode,
			CustomMode = Config.CustomMovementMode,
			Context = "[SplineOrbit][Move]"
		});
		if (!IsRunning)
		{
			return false;
		}
		Animation?.StopModelBuffer();
		ApplyLocation(0f, teleport: true);
		if (IsRunning)
		{
			AddEscortTags();
		}
		UpdateDebugDraw(0f);
		if (IsRunning)
		{
			LogMovementState("[SplineOrbit][Move] 伴飞启动成功");
		}
		return IsRunning;
	}

	private void AddEscortTags()
	{
		BaseTagComponent tagComponent = TagComponent;
		IReadOnlyList<string> stringArrayConfig = ConfigCommonParamById.GetStringArrayConfig("canglong_escort_player_tags");
		if (tagComponent == null || !((EntityComponent)tagComponent).Valid || stringArrayConfig == null || stringArrayConfig.Count == 0)
		{
			return;
		}
		List<int> list = (EscortTags = new List<int>(stringArrayConfig.Count));
		foreach (string item in stringArrayConfig)
		{
			if (!IsRunning || !((EntityComponent)tagComponent).Valid)
			{
				break;
			}
			if (!string.IsNullOrEmpty(item))
			{
				int tagIdByName = GameplayTagUtils.GetTagIdByName(item);
				if (!tagComponent.HasTag(tagIdByName))
				{
					list.Add(tagIdByName);
					tagComponent.AddTag(tagIdByName);
				}
			}
		}
	}

	private bool FailPrepare(string reason)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("EntityId", ((ObjectBase)Entity).Id);
		buffer[1] = ("SplineId", Config?.SplineId);
		buffer[2] = ("Reason", reason);
		instance.Error((ELogModule)85, (ELogAuthor)43, "[SplineOrbit][Move] 样条伴飞启动失败", (ReadOnlySpan<(string, object)>)buffer);
		Dispose();
		return false;
	}

	public void UpdateMove(float deltaSeconds)
	{
		if (!IsRunning)
		{
			return;
		}
		if (!CanRun())
		{
			MoveEnd(ELevelEventState.Failure);
		}
		else
		{
			if (WorldController.Instance.GetIsWorldOriginInUiMode())
			{
				return;
			}
			Actor.LastActorLocation.DeepCopy(Actor.ActorLocationProxy);
			Actor.LastActorRotation.DeepCopy(Actor.ActorRotationProxy);
			float num = Entity.GetComponent<PawnTimeScaleComponent>()?.CurrentTimeScale ?? 1f;
			DiscardExternalMovement(deltaSeconds * num);
			Actor.ClearInput(onlyMove: true, clearInputModel: false);
			Animation?.ConsumeRootMotion();
			if (TickManager.Frozen || deltaSeconds <= 0f || num <= 0f)
			{
				UpdateDebugDraw(deltaSeconds);
				return;
			}
			int currentSplinePointIndex = CurrentSplinePointIndex;
			if (!Evaluate())
			{
				MoveEnd(ELevelEventState.Failure);
				return;
			}
			ApplyLocation(deltaSeconds, teleport: false, num);
			UpdateDebugDraw(deltaSeconds);
			if (CurrentSplinePointIndex != currentSplinePointIndex)
			{
				Config?.SplinePointChanged?.Invoke(CurrentSplinePointIndex);
			}
		}
	}

	private bool Evaluate()
	{
		if (Path == null || Config == null || !TryGetTargetSplineProgress(out var distance, out var pointIndex) || !Path.Evaluate(distance, Location, Tangent, Up))
		{
			return false;
		}
		CurrentSplineDistance = Math.Clamp(distance, 0.0, Path.Length);
		CurrentSplinePointIndex = pointIndex;
		return true;
	}

	private bool TryGetTargetSplineProgress(out double distance, out int pointIndex)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (TargetMove != null)
		{
			return TargetMove.MoveController.TryGetSplineDistance(Config.SplineId, out distance, out pointIndex);
		}
		Vector scratch = Scratch;
		FVectorDouble val = TargetActor.Owner.D_K2_GetActorLocation();
		scratch.FromUeVector(ref val);
		return Path.TryGetClosestSplineProgress(Scratch, out distance, out pointIndex);
	}

	private void DiscardExternalMovement(float deltaSeconds)
	{
		Move.GetAndConsumeAddMove(deltaSeconds, Scratch, Rotation);
	}

	private static double GetFollowAlpha(double distance, double deltaSeconds, double timeScale)
	{
		if (!double.IsFinite(distance) || !double.IsFinite(deltaSeconds) || !double.IsFinite(timeScale) || deltaSeconds <= 0.0 || timeScale <= 0.0)
		{
			return 0.0;
		}
		if (distance <= 0.0)
		{
			return 1.0;
		}
		double num = Math.Min(deltaSeconds * timeScale, 0.05);
		return Math.Min(1.0, 2000.0 * num / distance);
	}

	private void ApplyLocation(float deltaSeconds, bool teleport, double timeScale = 1.0)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		StepStartLocation.DeepCopy(Actor.ActorLocationProxy);
		if (teleport)
		{
			AppliedLocation.DeepCopy(Location);
		}
		else
		{
			double followAlpha = GetFollowAlpha(Vector.Dist(StepStartLocation, Location), deltaSeconds, timeScale);
			Vector.Lerp(StepStartLocation, Location, followAlpha, AppliedLocation);
		}
		MathUtils.Instance.LookRotationForwardFirst(Tangent, Up, (object)Rotation);
		Actor.SetActorRotation(Rotation.ToUeRotator(), "[SplineOrbit][Move]", sweep: false);
		if (!IsRunning)
		{
			return;
		}
		if (teleport)
		{
			if (!Actor.SetActorLocation(AppliedLocation.ToUeVector(false), "[SplineOrbit][Move]", sweep: false))
			{
				MoveEnd(ELevelEventState.Failure);
				return;
			}
		}
		else if (deltaSeconds > 0f)
		{
			AppliedLocation.Subtraction(Actor.ActorLocationProxy, Scratch);
			Move.MoveCharacter(Scratch, deltaSeconds, "[SplineOrbit][Move]");
		}
		if (IsRunning)
		{
			if (teleport)
			{
				Actor.ResetAllCachedTime();
			}
			Velocity.Reset();
			if (!teleport && deltaSeconds > 0f && float.IsFinite(deltaSeconds))
			{
				Actor.ActorLocationProxy.Subtraction(StepStartLocation, Velocity);
				Velocity.MultiplyEqual(1.0 / (double)deltaSeconds);
			}
			Actor.SetActorVelocity(Velocity);
			Move.Speed = (float)Velocity.Size();
			Move.IsMoving = Move.Speed > 0f;
			Move.HasMoveInput = Move.IsMoving;
		}
	}

	private bool CanRun()
	{
		int num;
		if (Config != null && ((ObjectBase)Entity).Valid)
		{
			Entity target = Config.Target;
			if (target != null && ((ObjectBase)target).Valid)
			{
				CharacterActorComponent actor = Actor;
				if (actor != null && ((EntityComponent)actor).Valid)
				{
					BaseMoveComponent move = Move;
					if (move != null && ((EntityComponent)move).Valid)
					{
						BaseActorComponent targetActor = TargetActor;
						if (targetActor != null && ((EntityComponent)targetActor).Valid && TargetActor.Owner != null && (TargetMove == null || ((EntityComponent)TargetMove).Valid))
						{
							UeMovementTickManageComponent tickManager = TickManager;
							if (tickManager != null && ((EntityComponent)tickManager).Valid && Actor.IsMoveAutonomousProxy && !TickManager.TeleportLock)
							{
								num = ((((AActor)Actor.Actor).GetAttachRootParentActor() == null) ? 1 : 0);
								goto IL_00dc;
							}
						}
					}
				}
			}
		}
		num = 0;
		goto IL_00dc;
		IL_00dc:
		bool flag = (byte)num != 0;
		if (flag)
		{
			EMovementTickMode tickMode = TickManager.TickMode;
			bool flag2 = ((tickMode == EMovementTickMode.None || tickMode == EMovementTickMode.UeUpdate) ? true : false);
			flag = !flag2;
		}
		if (flag)
		{
			Func<bool>? canContinue = Config.CanContinue;
			if (canContinue == null || canContinue())
			{
				if (IsRunning && HasAppliedMovementMode)
				{
					return OwnsMovementMode();
				}
				return true;
			}
		}
		return false;
	}

	private bool OwnsMovementMode()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Invalid comparison between Unknown and I4
		if (HasAppliedMovementMode && Config != null && ((EntityComponent)Move).Valid && Move.CharacterMovement != null && Move.CharacterMovement.MovementMode == TEnumAsByte<EMovementMode>.op_Implicit(Config.MovementMode))
		{
			if ((int)Config.MovementMode == 6)
			{
				return Move.CharacterMovement.CustomMovementMode == Config.CustomMovementMode;
			}
			return true;
		}
		return false;
	}

	public void MoveEnd(ELevelEventState result)
	{
		if (IsRunning)
		{
			Action<ELevelEventState>? action = Config?.Callback;
			StopMove();
			action?.Invoke(result);
		}
	}

	public void StopMove()
	{
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		Debug = null;
		if (!IsRunning)
		{
			Path = null;
			Config = null;
			return;
		}
		IsRunning = false;
		Action? action = Config?.Stopped;
		UnregisterEvents();
		if (MovementTickDisableHandle != 0)
		{
			Move.RemoveInputMovementLock(InputLock);
			Move.RemoveRotationLock(InputLock);
			Move.IsSpecialMove = false;
			Move.Speed = 0f;
			Move.IsMoving = false;
			Move.HasMoveInput = false;
			if (((EntityComponent)Move).Valid)
			{
				DiscardExternalMovement(0f);
			}
			if (SyncAcquired)
			{
				Move.MoveController.DisableAutoSync();
				SyncAcquired = false;
			}
			if (((EntityComponent)Actor).Valid && ((UnrealObject)Actor.Actor).IsValid() && Actor.IsMoveAutonomousProxy)
			{
				Actor.ClearInput(onlyMove: true, clearInputModel: false);
				Move.SetForceSpeed((IVector)(object)Vector.ZeroVectorProxy);
			}
			if (RestoreMovementModeOnStop && ((EntityComponent)Actor).Valid && ((UnrealObject)Actor.Actor).IsValid() && Actor.IsMoveAutonomousProxy && !TickManager.TeleportLock && ((AActor)Actor.Actor).GetAttachRootParentActor() == null)
			{
				SplineOrbitFollowConfig? config = Config;
				if ((config == null || config.CanContinue?.Invoke() != false) && OwnsMovementMode())
				{
					Actor.Actor.KuroSetMovementMode(new SetMovementModeInfo
					{
						Mode = Config.ExitMovementMode,
						CustomMode = Config.ExitCustomMovementMode,
						Context = "[SplineOrbit][Move]"
					});
				}
			}
			((EntityComponent)TickManager).Enable((int?)MovementTickDisableHandle, "[SplineOrbit][Move]");
			MovementTickDisableHandle = 0;
			LogMovementState("[SplineOrbit][Move] 伴飞停止并释放移动控制");
		}
		Path = null;
		Config = null;
		Action? onStopped = OnStopped;
		OnStopped = null;
		RemoveEscortTags();
		onStopped?.Invoke();
		action?.Invoke();
	}

	private void RemoveEscortTags()
	{
		List<int> escortTags = EscortTags;
		EscortTags = null;
		BaseTagComponent tagComponent = TagComponent;
		if (escortTags == null || tagComponent == null || !((EntityComponent)tagComponent).Valid)
		{
			return;
		}
		foreach (int item in escortTags)
		{
			if (!((EntityComponent)tagComponent).Valid)
			{
				break;
			}
			tagComponent.RemoveTag(item);
		}
	}

	public void Dispose()
	{
		StopMove();
	}

	private void RegisterEvents()
	{
		EventsRegistered = true;
		EventSystem.Instance.AddWithTarget(Entity, EEventName.CharOnRoleDeadTargetSelf, OnOwnerDead);
		EventSystem.Instance.AddWithTarget(Config.Target, EEventName.CharOnRoleDeadTargetSelf, OnTargetDead);
		EventSystem.Instance.Add(EEventName.ClearWorld, (Action)OnWorldClear);
		if (Actor.IsRoleAndCtrlByMe)
		{
			EventSystem.Instance.Add<bool>(EEventName.TeleportStart, OnTeleport);
			EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnBeforeChangeRole, OnBeforeChangeRole);
		}
	}

	private void UnregisterEvents()
	{
		if (EventsRegistered)
		{
			EventsRegistered = false;
			EventSystem.Instance.RemoveWithTarget(Entity, EEventName.CharOnRoleDeadTargetSelf, OnOwnerDead);
			EventSystem.Instance.RemoveWithTarget(Config.Target, EEventName.CharOnRoleDeadTargetSelf, OnTargetDead);
			EventSystem.Instance.Remove(EEventName.ClearWorld, (Action)OnWorldClear);
			EventSystem.Instance.Remove<bool>(EEventName.TeleportStart, OnTeleport);
			EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnBeforeChangeRole, OnBeforeChangeRole);
		}
	}

	private void Interrupt(string reason, bool restoreMode)
	{
		RestoreMovementModeOnStop = restoreMode;
		MoveEnd(ELevelEventState.Failure);
	}

	private void OnOwnerDead()
	{
		Interrupt("OwnerDead", restoreMode: false);
	}

	private void OnTargetDead()
	{
		Interrupt("TargetDead", restoreMode: true);
	}

	private void OnWorldClear()
	{
		Interrupt("ClearWorld", restoreMode: false);
	}

	private void OnTeleport(bool _)
	{
		Interrupt("Teleport", restoreMode: false);
	}

	private void OnBeforeChangeRole(EntityHandle next, EntityHandle? previous)
	{
		if (previous?.Id == ((ObjectBase)Entity).Id && next.Id != ((ObjectBase)Entity).Id)
		{
			Interrupt("ChangeRole", restoreMode: false);
		}
	}

	private void LogMovementState(string message)
	{
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		UCharacterMovementComponent val = ((((EntityComponent)Move).Valid && ((EntityComponent)Actor).Valid && ((UnrealObject)Actor.Actor).IsValid()) ? Move.CharacterMovement : null);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray6<(string, object)> buffer = default;
		buffer[0] = ("EntityId", ((ObjectBase)Entity).Id);
		buffer[1] = ("Handle", MoveHandle);
		buffer[2] = ("SplineId", Config?.SplineId);
		buffer[3] = ("MovementMode", (val != null) ? new Nullable(val.MovementMode) : ((Nullable)null));
		buffer[4] = ("CustomMovementMode", (val != null) ? new byte?(val.CustomMovementMode) : ((byte?)null));
		buffer[5] = ("RestoreOnStop", RestoreMovementModeOnStop);
		instance.Info((ELogModule)85, (ELogAuthor)43, message, (ReadOnlySpan<(string, object)>)buffer);
	}

	private void UpdateDebugDraw(float deltaSeconds)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (!MoveToLocationController.DebugDraw || !GlobalData.IsPlayInEditor || !IsRunning || Path == null)
		{
			Debug = null;
			return;
		}
		DebugState debugState = Debug ?? (Debug = new DebugState());
		if (!UpdateDebugProgress(debugState, deltaSeconds))
		{
			return;
		}
		UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, Actor.ActorLocation, 15f, 8, (Nullable)ColorUtils.LinearGreen, 3f, 0f);
		debugState.RefreshDelay -= deltaSeconds;
		if (!(debugState.RefreshDelay > 0f))
		{
			debugState.RefreshDelay = 0.2f;
			DrawDebugCrossSection(debugState, 0.25f, out var radius, out var angle, out var offset);
			if (DrawDebugPath(debugState, 0.25f))
			{
				DrawDebugSummary(debugState, 0.25f, radius, angle, offset);
			}
		}
	}

	private bool UpdateDebugProgress(DebugState debug, float deltaSeconds)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = TargetActor.Owner;
		if (owner == null)
		{
			return false;
		}
		Vector targetLocation = debug.TargetLocation;
		FVectorDouble val = owner.D_K2_GetActorLocation();
		targetLocation.FromUeVector(ref val);
		debug.LogCooldown = Math.Max(0f, debug.LogCooldown - deltaSeconds);
		if (debug.HasPrevious && Math.Abs(CurrentSplineDistance - debug.PreviousDistance) > Path.Length * 0.5)
		{
			DrawDebugLine(debug.PreviousDesiredLocation, Location, ColorUtils.LinearRed, 3f);
			if (debug.LogCooldown <= 0f)
			{
				debug.LogCooldown = 1f;
			}
		}
		debug.HasPrevious = true;
		debug.PreviousDistance = CurrentSplineDistance;
		debug.PreviousLocation.DeepCopy(Actor.ActorLocationProxy);
		debug.PreviousDesiredLocation.DeepCopy(Location);
		debug.PreviousTargetLocation.DeepCopy(debug.TargetLocation);
		return true;
	}

	private void DrawDebugCrossSection(DebugState debug, float duration, out double radius, out double angle, out double offset)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		DrawDebugLine(Actor.ActorLocationProxy, Location, ColorUtils.LinearRed, duration);
		Path.GetDebugSample(CurrentSplineDistance, debug.Center, out radius, out angle, out offset);
		Tangent.Multiply(offset, debug.CircleCenter);
		debug.CircleCenter.AdditionEqual(debug.Center);
		Up.CrossProduct(Tangent, debug.Right);
		DrawDebugLine(debug.TargetLocation, debug.Center, ColorUtils.LinearBlue, duration);
		DrawDebugLine(debug.Center, debug.CircleCenter, ColorUtils.LinearWhite, duration);
		DrawDebugLine(debug.CircleCenter, Location, ColorUtils.LinearGreen, duration);
		Tangent.Multiply(200.0, debug.Point);
		debug.Point.AdditionEqual(debug.Center);
		UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)GlobalData.World, debug.Center.ToUeVector(false), debug.Point.ToUeVector(false), 20f, ColorUtils.LinearWhite, duration, 2f);
		for (int i = 0; i <= 24; i++)
		{
			double num = (double)i * (Math.PI / 12.0);
			double num2 = Math.Cos(num);
			double num3 = Math.Sin(num);
			debug.Point.Set(debug.CircleCenter.X + radius * (num2 * Up.X + num3 * debug.Right.X), debug.CircleCenter.Y + radius * (num2 * Up.Y + num3 * debug.Right.Y), debug.CircleCenter.Z + radius * (num2 * Up.Z + num3 * debug.Right.Z));
			if (i > 0)
			{
				DrawDebugLine(debug.PreviousCircle, debug.Point, ColorUtils.LinearWhite, duration);
			}
			debug.PreviousCircle.DeepCopy(debug.Point);
		}
	}

	private bool DrawDebugPath(DebugState debug, float duration)
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i <= 64; i++)
		{
			double distance = Path.Length * (double)i / 64.0;
			Path.GetDebugSample(distance, debug.Center, out var _, out var _, out var _);
			if (!Path.Evaluate(distance, debug.Point, debug.Tangent, debug.Up))
			{
				return false;
			}
			if (i == 0)
			{
				debug.StartCenter.DeepCopy(debug.Center);
				debug.StartPoint.DeepCopy(debug.Point);
				debug.StartTangent.DeepCopy(debug.Tangent);
				debug.StartUp.DeepCopy(debug.Up);
			}
			else
			{
				DrawDebugLine(debug.PreviousCenter, debug.Center, ColorUtils.LinearBlue, duration);
				DrawDebugLine(debug.PreviousPoint, debug.Point, ColorUtils.LinearGreen, duration);
			}
			debug.PreviousCenter.DeepCopy(debug.Center);
			debug.PreviousPoint.DeepCopy(debug.Point);
		}
		return true;
	}

	private void DrawDebugSummary(DebugState debug, float duration, double radius, double angle, double offset)
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		double value = Vector.Dist(debug.StartCenter, debug.Center);
		double value2 = Vector.Dist(debug.StartPoint, debug.Point);
		double value3 = Math.Acos(Math.Clamp(debug.StartTangent.DotProduct(debug.Tangent), -1.0, 1.0)) * 180.0 / Math.PI;
		double value4 = Math.Acos(Math.Clamp(debug.StartUp.DotProduct(debug.Up), -1.0, 1.0)) * 180.0 / Math.PI;
		DrawDebugLine(debug.StartPoint, debug.Point, ColorUtils.LinearRed, duration);
		UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, debug.StartPoint.ToUeVector(false), 30f, 8, (Nullable)ColorUtils.LinearWhite, duration, 0f);
		UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, debug.Point.ToUeVector(false), 30f, 8, (Nullable)ColorUtils.LinearRed, duration, 0f);
		UKismetSystemLibrary.D_DrawDebugString((UObject)(object)GlobalData.World, debug.StartPoint.ToUeVector(false), "Orbit Start", (AActor)null, (Nullable)ColorUtils.LinearWhite, duration);
		UKismetSystemLibrary.D_DrawDebugString((UObject)(object)GlobalData.World, debug.Point.ToUeVector(false), "Orbit End", (AActor)null, (Nullable)ColorUtils.LinearRed, duration);
		debug.Point.DeepCopy(Location);
		Vector point = debug.Point;
		point.Z += 100.0;
		UKismetSystemLibrary.D_DrawDebugString((UObject)(object)GlobalData.World, debug.Point.ToUeVector(false), $"SplineOrbit {Config.SplineId}: d={CurrentSplineDistance:F1}/{Path.Length:F1}cm r={radius:F1}cm angle={angle:F1}deg offset={offset:F1}cm\nFollow: lag={Vector.Dist(Actor.ActorLocationProxy, Location):F1}cm speed={Move.Speed:F1}/{2000.0:F1}cm/s\nSeam: spline={value:F1}cm orbit={value2:F1}cm tangent={value3:F1}deg up={value4:F1}deg", (AActor)null, (Nullable)ColorUtils.LinearWhite, duration);
	}

	private static void DrawDebugLine(Vector from, Vector to, FLinearColor color, float duration)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)GlobalData.World, from.ToUeVector(false), to.ToUeVector(false), color, duration, 0f);
	}
}
