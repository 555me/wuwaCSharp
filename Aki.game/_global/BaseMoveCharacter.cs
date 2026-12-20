using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.MonsterGroup;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move;
using CSharpScript.Game.Utils;
using Google.Protobuf;
using UnrealEngine;

public class BaseMoveCharacter : IMoveLogic
{
	private const int DEFAULT_TURN_SPEED = 360;

	private const int END_DISTANCE = 30;

	private const int NAV_DISTANCE = 200;

	private const int NO_RESET_ANGLE = 20;

	private const int NO_RESET_DISTANCE = 50;

	private const int PER_TICK_MIN_MOVE_SPEED = 30;

	private const int WHILE_UPDATE_MOVE_POINT_COUNT = 2;

	private int PbDataId;

	private Entity? Entity;

	private CharacterActorComponent? ActorComp;

	private BaseUnifiedStateComponent? UnifiedComp;

	private CharacterAiComponent? AiComp;

	private List<CharacterAiComponent> FollowerAiComps = new List<CharacterAiComponent>();

	private MoveCharacterConfig? MoveConfig;

	private float Distance;

	private bool IsFly;

	private bool Navigation;

	private float TurnSpeed;

	private bool UsePreLocation;

	private readonly Vector PreLocation = Vector.Create();

	private bool ReturnTimeoutFailed;

	private double TimeoutTime;

	private double CurTimeoutTime;

	private double LastFrameDistance;

	private readonly Vector CacheVector = Vector.Create();

	private readonly Vector CacheVector2 = Vector.Create();

	private readonly Vector CacheMovePoint = Vector.Create();

	private List<Vector>? CachePath;

	private List<Vector>? MovePath;

	private List<Vector>? NavigationPath;

	private double DeltaTime;

	private bool Moving;

	private Action<ELevelEventState>? OnMoveEndCallback;

	private readonly PatrolMovePointsLogic PointsLogic = new PatrolMovePointsLogic();

	private readonly PatrolMoveLogic MoveLogic = new PatrolMoveLogic();

	private bool PlayerWalkState;

	public Action? OnStopped { get; set; }

	public Vector CurrentToLocation => PointsLogic.TargetPoint.Position;

	public bool IsRunning => Moving;

	public void Init(Entity entity)
	{
		Entity = entity;
		ActorComp = Entity.GetComponent<CharacterActorComponent>();
		UnifiedComp = Entity.GetComponent<BaseUnifiedStateComponent>();
		AiComp = Entity.GetComponent<CharacterAiComponent>();
		PbDataId = ActorComp.CreatureData.GetPbDataId();
		CachePath = new List<Vector>();
		Moving = false;
		PointsLogic.Init(ActorComp);
		MoveLogic.Init(Entity);
		if (!EventSystem.Instance.HasWithTarget<ECharPositionState, ECharPositionState>(Entity, EEventName.CharOnPositionStateChanged, OnPositionStateChange))
		{
			EventSystem.Instance.AddWithTarget<ECharPositionState, ECharPositionState>(Entity, EEventName.CharOnPositionStateChanged, OnPositionStateChange);
		}
	}

	public void UpdateMove(float deltaSeconds)
	{
		if (!IsRunning)
		{
			return;
		}
		if (PointsLogic.TargetPoint == null)
		{
			MoveEnd(ELevelEventState.Failure);
			return;
		}
		DeltaTime += deltaSeconds;
		if (DeltaTime > 1.0)
		{
			DeltaTime = 0.0;
			UpdateMoveStateAndSpeed();
		}
		if (GlobalData.IsPlayInEditor && MoveToLocationController.DebugDraw)
		{
			DrawDebug();
		}
		UpdateMoveInternal(deltaSeconds);
		if (AiComp == null || !PointsLogic.FindNearestPointOnPath(CacheVector))
		{
			return;
		}
		AiComp.HatredInitLocation.DeepCopy(CacheVector);
		foreach (CharacterAiComponent followerAiComp in FollowerAiComps)
		{
			followerAiComp.HatredInitLocation.DeepCopy(CacheVector);
		}
	}

	private void UpdateMoveInternal(float deltaSeconds)
	{
		if (CheckEndDistanceAllPoints())
		{
			return;
		}
		bool flag = false;
		bool flag2 = false;
		int num;
		if (!IsFly)
		{
			BaseUnifiedStateComponent? unifiedComp = UnifiedComp;
			num = ((unifiedComp != null && unifiedComp.PositionState == ECharPositionState.Climb) ? 1 : 0);
		}
		else
		{
			num = 1;
		}
		bool flag3 = (byte)num != 0;
		bool flag4 = MoveLogic.UpdateMove(deltaSeconds);
		int num2 = 0;
		while (!flag4 && IsRunning && num2 < 2)
		{
			num2++;
			flag2 = flag2 || PointsLogic.TargetPoint.Index >= 0;
			OnArriveMovePoint();
			if (HandleArriveLastPoint(deltaSeconds))
			{
				return;
			}
			flag = true;
			if (!ChangeNextPoint())
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("EntityId", ((ObjectBase)Entity).Id);
				buffer[1] = ("PbDataId", PbDataId);
				instance.Warn((ELogModule)97, (ELogAuthor)43, "未能正常获取下个移动点，巡逻失败结束", (ReadOnlySpan<(string, object)>)buffer);
				MoveEnd(ELevelEventState.Failure);
				return;
			}
			MoveCharacterConfig? moveConfig = MoveConfig;
			if (moveConfig != null && moveConfig.ResetAllPoints == true)
			{
				break;
			}
			flag4 = MoveLogic.UpdateMove(deltaSeconds);
		}
		if (!flag3 && MoveLogic.ResetLastPointCondition() && CheckResetCondition())
		{
			ResetLastPatrolPoint(deltaSeconds);
		}
		if (flag & flag2)
		{
			SyncToController();
		}
		if (ReturnTimeoutFailed && deltaSeconds > 0.0001f)
		{
			CheckTimeout(deltaSeconds, flag);
		}
	}

	private bool CheckEndDistanceAllPoints()
	{
		MoveCharacterConfig? moveConfig = MoveConfig;
		if (moveConfig == null || moveConfig.EndDistanceAllPoints != true)
		{
			return false;
		}
		IList<MoveCharacterPoint> movePoint = PointsLogic.MovePoint;
		if (movePoint == null || movePoint.Count == 0)
		{
			return false;
		}
		MoveCharacterPoint moveCharacterPoint = movePoint[movePoint.Count - 1];
		if (moveCharacterPoint == null)
		{
			return false;
		}
		CharacterActorComponent actorComp = ActorComp;
		if (((!IsFly) ? GravityUtils.Instance.GetDistSquared2dForActor(actorComp, actorComp.ActorLocationProxy, moveCharacterPoint.Position) : Vector.DistSquared(actorComp.ActorLocationProxy, moveCharacterPoint.Position)) <= (double)(Distance * Distance))
		{
			PointsLogic.OnArriveMovePoint(moveCharacterPoint);
			StopAtLastPoint();
			SyncToController();
			MoveEnd(ELevelEventState.Success);
			return true;
		}
		return false;
	}

	private bool HandleArriveLastPoint(float deltaSeconds)
	{
		if (!PointsLogic.CheckMoveLastPoint())
		{
			return false;
		}
		bool flag = MoveLogic.ResetLastPointCondition();
		BaseUnifiedStateComponent? unifiedComp = UnifiedComp;
		int num;
		if (unifiedComp == null || unifiedComp.PositionState != ECharPositionState.Climb)
		{
			if (IsFly)
			{
				MoveCharacterConfig? moveConfig = MoveConfig;
				num = ((moveConfig == null || !moveConfig.ContinueMoveOnEnd) ? 1 : 0);
			}
			else
			{
				num = 1;
			}
		}
		else
		{
			num = 0;
		}
		if (((uint)num & (flag ? 1u : 0u)) != 0)
		{
			ResetLastPatrolPoint(deltaSeconds);
		}
		MoveCharacterConfig? moveConfig2 = MoveConfig;
		if (moveConfig2 != null && moveConfig2.EnablePlayerAccurateMoveToTarget == true)
		{
			ActorComp?.ClearInput();
			MoveLogic.ForceSetToLastPatrolPoint(CurrentToLocation, deltaSeconds);
			if (((EntityComponent)UnifiedComp).Valid && CharacterUnifiedStateTypes.LegalMoveStates.GetValueOrDefault(UnifiedComp.PositionState).Contains(ECharMoveState.Stand))
			{
				UnifiedComp.SetMoveState(ECharMoveState.Stand);
			}
		}
		StopAtLastPoint();
		MoveCharacterConfig? moveConfig3 = MoveConfig;
		if (moveConfig3 == null || moveConfig3.NoAsyncPoint != true)
		{
			SyncToController();
		}
		MoveEnd(ELevelEventState.Success);
		return true;
	}

	private void StopAtLastPoint()
	{
		ActorComp.ClearInput();
		MoveCharacterConfig? moveConfig = MoveConfig;
		if (moveConfig == null || !moveConfig.ContinueMoveOnEnd)
		{
			ActorComp.SetActorVelocity(Vector.ZeroVectorProxy);
		}
	}

	private void ResetLastPatrolPoint(float deltaSeconds)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		MoveLogic.ResetLastPatrolPoint(deltaSeconds);
		CacheVector.DeepCopy(CurrentToLocation);
		CacheVector.SubtractionEqual(ActorComp.ActorLocationProxy);
		if (!IsFly)
		{
			CacheVector.Z = 0.0;
		}
		CacheVector.Normalize(9.99999993922529E-09);
		ActorComp?.ClearInput();
		ActorComp?.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(CacheVector));
		double num = ActorComp.ActorVelocityProxy.Size();
		CacheVector.MultiplyEqual(num);
		ActorComp.ActorVelocityProxy.Set(CacheVector.X, CacheVector.Y, CacheVector.Z);
		MoveConfig?.OnResetLocationCallback?.Invoke();
	}

	private void CheckTimeout(float deltaSeconds, bool changePoint)
	{
		double num = Vector.Dist(ActorComp.ActorLocationProxy, CurrentToLocation);
		if ((Math.Abs(LastFrameDistance - num) / (double)deltaSeconds > 30.0 || LastFrameDistance == 0.0) | changePoint)
		{
			CurTimeoutTime = TimeoutTime;
		}
		else
		{
			CurTimeoutTime -= deltaSeconds;
			if (CurTimeoutTime <= 0.0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("EntityId", ((ObjectBase)Entity).Id);
				buffer[1] = ("PbDataId", PbDataId);
				buffer[2] = ("超时时限", TimeoutTime);
				instance.Warn((ELogModule)97, (ELogAuthor)43, "检测到移动行为不符合预期,持续卡住超时,返回移动失败", (ReadOnlySpan<(string, object)>)buffer);
				MoveEnd(ELevelEventState.Failure);
				return;
			}
		}
		LastFrameDistance = num;
	}

	private bool ChangeNextPoint()
	{
		if (UsePreLocation)
		{
			UsePreLocation = false;
		}
		if (PointsLogic.ChangeToNextPoint())
		{
			return GenerateMovePoint(PointsLogic.GetPreviousLocation(), PointsLogic.TargetPoint.Position, Navigation, selfPos: false);
		}
		return false;
	}

	private bool CheckResetCondition()
	{
		MoveCharacterConfig? moveConfig = MoveConfig;
		if (moveConfig != null && moveConfig.ResetAllPoints == true)
		{
			return true;
		}
		Vector previousLocation = PointsLogic.GetPreviousLocation();
		if (previousLocation == null)
		{
			return false;
		}
		CacheVector.DeepCopy(ActorComp.ActorLocationProxy);
		CacheVector.SubtractionEqual(previousLocation);
		if (!IsFly)
		{
			CacheVector.Z = 0.0;
		}
		double num = CacheVector.Size();
		CacheVector2.DeepCopy(CurrentToLocation);
		CacheVector2.SubtractionEqual(previousLocation);
		if (!IsFly)
		{
			CacheVector2.Z = 0.0;
		}
		double num2 = CacheVector2.Size();
		if (num == 0.0 || num2 == 0.0)
		{
			return false;
		}
		double d = CacheVector.DotProduct(CacheVector2) / (num * num2);
		double num3 = 57.295780181884766 * Math.Acos(d);
		CacheVector.CrossProduct(CacheVector2, CacheVector);
		double num4 = CacheVector.Size() / num2;
		if (num3 > 0.0 && num3 < 20.0 && num4 < 50.0)
		{
			return false;
		}
		return true;
	}

	public void StopMove()
	{
		if (IsRunning)
		{
			ActorComp.ClearInput();
			PointsLogic.UpdatePreIndex();
			StopMoveInternal();
		}
	}

	public void Dispose()
	{
		StopMoveInternal();
	}

	private void StopMoveInternal()
	{
		MoveLogic.StopMove();
		CachePath = new List<Vector>();
		Moving = false;
		UsePreLocation = true;
		PreLocation.DeepCopy(ActorComp.ActorLocationProxy);
		if (Entity != null && EventSystem.Instance.HasWithTarget<ECharPositionState, ECharPositionState>(Entity, EEventName.CharOnPositionStateChanged, OnPositionStateChange))
		{
			EventSystem.Instance.RemoveWithTarget<ECharPositionState, ECharPositionState>(Entity, EEventName.CharOnPositionStateChanged, OnPositionStateChange);
		}
		Action? onStopped = OnStopped;
		OnStopped = null;
		onStopped?.Invoke();
	}

	public void MoveAlongPath(MoveCharacterConfig config)
	{
		if (ActorComp == null)
		{
			Entity? entity = Entity;
			CreatureDataComponent creatureDataComponent = ((entity != null) ? entity.GetComponent<CreatureDataComponent>() : null);
			Log instance = Log.Instance;
			(string, object) reference = ("PbDataId", creatureDataComponent?.GetPbDataId());
			instance.Warn((ELogModule)97, (ELogAuthor)51, "[BaseMoveCharacter.MoveAlongPath]获取ActorComp失败", new ReadOnlySpan<(string, object)>(in reference));
			return;
		}
		Moving = true;
		MoveConfig = config;
		TurnSpeed = config.InitialTurnSpeed ?? config.TurnSpeed ?? 360f;
		Navigation = config.Navigation && !config.IsFly;
		Distance = config.Distance ?? 30f;
		OnMoveEndCallback = config.Callback;
		if (config.ReturnTimeoutFailed.HasValue && config.ReturnTimeoutFailed.Value != 0f)
		{
			ReturnTimeoutFailed = true;
			TimeoutTime = config.ReturnTimeoutFailed.Value;
			CurTimeoutTime = config.ReturnTimeoutFailed.Value;
		}
		else
		{
			ReturnTimeoutFailed = false;
		}
		PointsLogic.UpdateMovePoints(config);
		AiComp?.InitPathMovePoints(config);
		MonsterPatrolInfo monsterInfoByEntityId = MonsterGroupPatrolModel.Instance.GetMonsterInfoByEntityId(((ObjectBase)Entity).Id);
		FollowerAiComps.Clear();
		if (monsterInfoByEntityId?.Group != null && monsterInfoByEntityId.Group.GroupInfo.Count > 0)
		{
			foreach (MonsterPatrolInfo value in monsterInfoByEntityId.Group.GroupInfo.Values)
			{
				if (!value.IsCaptain)
				{
					CharacterAiComponent component = EntitySystem.Instance.GetComponent<CharacterAiComponent>(value.EntityId);
					if (component != null)
					{
						component.InitPathMovePoints(config);
						FollowerAiComps.Add(component);
					}
				}
			}
		}
		MoveCharacterPoint? targetPoint = PointsLogic.TargetPoint;
		IsFly = (targetPoint != null && targetPoint.PosState == ECharPositionState.Air) || config.IsFly;
		UpdateMoveStateAndSpeed();
		double num = Vector.Dist2D(PreLocation, ActorComp.ActorLocationProxy);
		bool flag = false;
		if (config.UsePreviousIndex == true && UsePreLocation && num > (double)Distance)
		{
			flag = GenerateMovePoint(PreLocation, PointsLogic.TargetPoint.Position, num > 200.0 || Navigation, selfPos: true);
		}
		else
		{
			UsePreLocation = false;
			flag = GenerateMovePoint(null, PointsLogic.TargetPoint.Position, Navigation || config.NavigateToStartPos == true, selfPos: true);
		}
		if (!flag)
		{
			MoveEnd(ELevelEventState.Failure);
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)Entity).Id);
			buffer[1] = ("PbDataId", PbDataId);
			instance2.Warn((ELogModule)97, (ELogAuthor)43, "未正常生成寻路路径，巡逻失败结束", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void MoveEnd(ELevelEventState endState)
	{
		UsePreLocation = false;
		Action<ELevelEventState>? onMoveEndCallback = OnMoveEndCallback;
		OnMoveEndCallback = null;
		StopMove();
		PointsLogic.Reset();
		if (PlayerWalkState)
		{
			SetPlayerWalkOrRun(ECharMoveState.Run);
			PlayerWalkState = false;
		}
		onMoveEndCallback?.Invoke(endState);
	}

	private bool GenerateMovePoint(Vector? start, Vector end, bool navigation, bool selfPos)
	{
		MovePath = new List<Vector>();
		if (selfPos || start == null)
		{
			CacheMovePoint.DeepCopy(ActorComp.LastActorLocation);
			if (!IsFly)
			{
				Vector cacheMovePoint = CacheMovePoint;
				cacheMovePoint.Z -= (double)ActorComp.HalfHeight;
			}
			MovePath.Add(CacheMovePoint);
		}
		if (start != null)
		{
			MovePath.Add(start);
		}
		MovePath.Add(end);
		if (!navigation)
		{
			MoveLogic.UpdateMovePath(MovePath, IsFly, TurnSpeed, Distance);
			return true;
		}
		NavigationPath = new List<Vector>();
		NavigationPath.Add(MovePath[0]);
		for (int i = 0; i < MovePath.Count - 1; i++)
		{
			CachePath = new List<Vector>();
			if (Vector.Dist2D(MovePath[i], MovePath[i + 1]) < (double)Distance)
			{
				NavigationPath.Add(MovePath[i + 1]);
				continue;
			}
			if (AddNavigationPath(MovePath[i], MovePath[i + 1], CachePath))
			{
				for (int j = 1; j < CachePath.Count; j++)
				{
					NavigationPath.Add(CachePath[j]);
				}
				continue;
			}
			MoveCharacterConfig? moveConfig = MoveConfig;
			if (moveConfig != null && moveConfig.ReturnFalseWhenNavigationFailed)
			{
				return false;
			}
			NavigationPath.Add(MovePath[i + 1]);
		}
		MoveLogic.UpdateMovePath(NavigationPath, IsFly, TurnSpeed, Distance);
		return true;
	}

	private bool AddNavigationPath(Vector start, Vector end, List<Vector> outPath)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (AiControllerLibrary.NavigationFindPath((UObject)(object)UObjectGlobals.GetWorld((UObject)(object)ActorComp.Owner), start.ToUeVector(false), end.ToUeVector(false), outPath, false, MoveConfig?.StrictNavigation))
		{
			return outPath.Count > 0;
		}
		return false;
	}

	public void PushMoveInfo()
	{
		EntitySimplyMoveInfoPackagePush val = EntitySimplyMoveInfoPackagePush.Create();
		EntitySimplyMoveInfo val2 = EntitySimplyMoveInfo.Create();
		val2.EntityId = MathUtils.Instance.NumberToLong(ActorComp.CreatureData.GetCreatureDataId());
		val2.Location = Vector.Create();
		val2.Location.X = (float)ActorComp.ActorLocationProxy.X;
		val2.Location.Y = (float)ActorComp.ActorLocationProxy.Y;
		val2.Location.Z = (float)ActorComp.ActorLocationProxy.Z;
		val2.Rotation = null;
		val.MoveInfos.Add(val2);
		Net.Instance.Send((EPushMessageId)27962, (IMessage)(object)val);
	}

	private void OnArriveMovePoint()
	{
		UpdateMoveStateAndSpeed();
		TurnSpeed = PointsLogic.TargetPoint?.TurnSpeed ?? MoveConfig?.TurnSpeed ?? 360f;
		PointsLogic.OnArriveMovePoint();
		MoveCharacterPoint? targetPoint = PointsLogic.TargetPoint;
		if (targetPoint != null && targetPoint.PosState.HasValue)
		{
			MoveCharacterPoint? targetPoint2 = PointsLogic.TargetPoint;
			IsFly = targetPoint2 != null && targetPoint2.PosState == ECharPositionState.Air;
		}
	}

	private void SyncToController()
	{
		MoveCharacterConfig? moveConfig = MoveConfig;
		if (moveConfig == null || moveConfig.NoAsyncPoint != true)
		{
			Entity.GetComponent<BaseMoveComponent>()?.MoveController.PushMoveInfo();
		}
	}

	private void OnPositionStateChange(ECharPositionState oldPositionState, ECharPositionState newPositionState)
	{
		if (PointsLogic.TargetPoint != null)
		{
			ECharMoveState? moveState = GetMoveState(PointsLogic.TargetPoint.MoveState);
			if (moveState.HasValue && CharacterUnifiedStateTypes.LegalMoveStates.GetValueOrDefault(newPositionState).Contains(moveState.Value))
			{
				UnifiedComp.SetMoveState(moveState.Value);
			}
		}
	}

	private void UpdateMoveStateAndSpeed()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (PointsLogic.TargetPoint == null)
		{
			return;
		}
		BaseMoveComponent component = Entity.GetComponent<BaseMoveComponent>();
		if (component == null)
		{
			return;
		}
		float? moveSpeed = PointsLogic.TargetPoint.MoveSpeed;
		if (IsFly)
		{
			ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
			{
				Mode = (EMovementMode)5,
				Context = "[BaseMoveCharacter.UpdateMoveStateAndSpeed]"
			});
			if (moveSpeed.HasValue && moveSpeed.Value != 0f)
			{
				component.SetMaxSpeed(moveSpeed.Value);
			}
			return;
		}
		if (moveSpeed.HasValue && moveSpeed.Value != 0f)
		{
			component.SetMaxSpeed(moveSpeed.Value);
		}
		ECharMoveState? moveState = GetMoveState(PointsLogic.TargetPoint.MoveState);
		if (moveState.HasValue && CharacterUnifiedStateTypes.LegalMoveStates.GetValueOrDefault(UnifiedComp.PositionState).Contains(moveState.Value))
		{
			if (moveState.Value == ECharMoveState.Walk || moveState.Value == ECharMoveState.Run)
			{
				SetPlayerWalkOrRun(moveState.Value);
			}
			UnifiedComp.SetMoveState(moveState.Value);
		}
	}

	private void SetPlayerWalkOrRun(ECharMoveState state)
	{
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null && actorComp.IsRoleAndCtrlByMe && UnifiedComp is CharacterUnifiedStateComponent)
		{
			(UnifiedComp as CharacterUnifiedStateComponent).MarkWalkOrRun(state == ECharMoveState.Walk);
			PlayerWalkState = state == ECharMoveState.Walk;
		}
	}

	private ECharMoveState? GetMoveState(Nullable state)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected I4, but got Unknown
		if (state.HasValue)
		{
			BaseUnifiedStateComponent? unifiedComp = UnifiedComp;
			if (unifiedComp != null && ((EntityComponent)unifiedComp).Valid)
			{
				EPatrolMoveState value = state.Value;
				switch (value - 1)
				{
				case 0:
					if (UnifiedComp.PositionState == ECharPositionState.Water)
					{
						return ECharMoveState.NormalSwim;
					}
					if (UnifiedComp.PositionState == ECharPositionState.Climb)
					{
						return ECharMoveState.NormalClimb;
					}
					return ECharMoveState.Walk;
				case 1:
					if (UnifiedComp.PositionState == ECharPositionState.Water)
					{
						return ECharMoveState.FastSwim;
					}
					if (UnifiedComp.PositionState == ECharPositionState.Climb)
					{
						return ECharMoveState.FastClimb;
					}
					return ECharMoveState.Run;
				case 2:
					if (UnifiedComp.PositionState == ECharPositionState.Water)
					{
						return ECharMoveState.FastSwim;
					}
					if (UnifiedComp.PositionState == ECharPositionState.Climb)
					{
						return ECharMoveState.FastClimb;
					}
					return ECharMoveState.Sprint;
				}
			}
		}
		return null;
	}

	private void DrawDebug()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (PointsLogic.MovePoint.Count != 0 && GlobalData.IsPlayInEditor)
		{
			int num = 10;
			int num2 = 30;
			for (int num3 = PointsLogic.MovePoint.Count - 1; num3 > -1; num3--)
			{
				Vector position = PointsLogic.MovePoint[num3].Position;
				UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, position.ToUeVector(false), (float)num2, num, (Nullable)((num3 == PointsLogic.TargetIndex) ? ColorUtils.LinearYellow : ColorUtils.LinearWhite), 1f, 0f);
			}
		}
	}
}
