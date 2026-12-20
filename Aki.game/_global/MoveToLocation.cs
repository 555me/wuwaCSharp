using System;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move;
using UnrealEngine;

public class MoveToLocation : IMoveLogic
{
	private Entity? Entity;

	private CharacterActorComponent? ActorComp;

	private CharacterAnimationComponent? AnimComp;

	private BaseUnifiedStateComponent? StateComp;

	[StaticVariableRuleIgnore]
	private static readonly Vector CacheVector = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector CacheVector2 = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector CacheVector3 = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Quat CacheQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private float DeltaTime = 1f;

	private float CurrentDistance;

	private readonly Vector DirectionVector = Vector.Create();

	private readonly Vector CurrentToTargetVector = Vector.Create();

	private int PbDataId;

	private readonly Vector LastPatrolPoint = Vector.Create(0.0, 0.0, 0.0);

	private readonly Vector StartMoveLocation = Vector.Create(0.0, 0.0, 0.0);

	private MoveToPointConfig? MoveToLocationConfig;

	private readonly Vector PointCacheVector = Vector.Create(0.0, 0.0, 0.0);

	private float CurTimeoutTime;

	private int TickProcessId;

	private Nullable RandomColor;

	public Action? OnStopped { get; set; }

	public bool IsRunning => GetCurrentMoveToLocation() != null;

	void IMoveLogic.StopMove()
	{
		StopMove();
	}

	public Vector? GetCurrentMoveToLocation()
	{
		return MoveToLocationConfig?.Position ?? null;
	}

	public void UpdateConfigMoveState(ECharMoveState? state)
	{
		if (MoveToLocationConfig != null)
		{
			MoveToLocationConfig.MoveState = state;
		}
	}

	public Vector? GetLastMoveToLocation()
	{
		Vector val = MoveToLocationConfig?.Position;
		MoveToPointConfig? moveToLocationConfig = MoveToLocationConfig;
		if (moveToLocationConfig == null || moveToLocationConfig.NextMovePointConfig?.Empty != true)
		{
			val = MoveToLocationConfig?.NextMovePointConfig?.Get(MoveToLocationConfig.NextMovePointConfig.Size - 1);
		}
		return val ?? null;
	}

	public float GetCurrentDistance()
	{
		MoveToPointConfig? moveToLocationConfig = MoveToLocationConfig;
		if (moveToLocationConfig != null && moveToLocationConfig.HasNextPoint())
		{
			Vector lastMoveToLocation = GetLastMoveToLocation();
			if (lastMoveToLocation != null)
			{
				return (float)((MoveToLocationConfig.IsFly.HasValue && MoveToLocationConfig.IsFly.Value) ? Vector.Dist(ActorComp.ActorLocationProxy, lastMoveToLocation) : Vector.Dist2D(ActorComp.ActorLocationProxy, lastMoveToLocation));
			}
		}
		return CurrentDistance;
	}

	public void Init(Entity entity)
	{
		Entity = entity;
		ActorComp = Entity.GetComponent<CharacterActorComponent>();
		StateComp = Entity.GetComponent<BaseUnifiedStateComponent>();
		AnimComp = Entity.GetComponent<CharacterAnimationComponent>();
		PbDataId = ActorComp.CreatureData.GetPbDataId();
	}

	public bool SetMoveToLocation(IMoveToPointConfig? location)
	{
		if (location == null)
		{
			return false;
		}
		Clear();
		UpdateMoveToLocationConfig(location);
		return true;
	}

	public void UpdateMove(float deltaSeconds)
	{
		if (MoveToLocationConfig == null)
		{
			return;
		}
		if (MoveToLocationController.DebugDraw && GlobalData.IsPlayInEditor)
		{
			DrawDebug();
		}
		DeltaTime += deltaSeconds;
		if (DeltaTime > 1f)
		{
			DeltaTime = 0f;
			UpdateMoveStateAndSpeed();
		}
		bool flag = UpdateMoveToDirection();
		if (!flag && TickProcessId == 0 && ShouldForceResetForLargeDelta(deltaSeconds))
		{
			TickProcessId = TickProcessSystem.Instance.RegisterOnceTickProcess((ETickingGroup)0, true, (Action<float>)((float delta) =>
			{
				TickProcessId = 0;
				ResetPullbackLocation();
			}));
		}
		else if (flag)
		{
			if (ResetLastPointCondition() && (MoveToLocationConfig.ResetCondition == null || MoveToLocationConfig.ResetCondition()))
			{
				ResetLastPatrolPoint(deltaSeconds);
			}
			MoveEnd(ELevelEventState.Success);
		}
		else if (MoveToLocationConfig.ReturnTimeoutFailed > 0.0001f)
		{
			CheckTimeout(deltaSeconds);
		}
	}

	public void ResetPullbackLocation()
	{
		if (TickProcessId == 0)
		{
			MoveToLocationConfig.UpdateTargetPosition();
			LastPatrolPoint.DeepCopy(MoveToLocationConfig.Position);
			ResetLastPatrolPoint(Time.Instance.DeltaTime * 0.001f);
			MoveEnd(ELevelEventState.Success);
		}
	}

	public void Dispose()
	{
		StopMove();
	}

	private void CheckTimeout(float deltaSeconds)
	{
		if ((float)Math.Sqrt(GravityUtils.Instance.GetDistSquared2dForActor(ActorComp, ActorComp.ActorLocationProxy, ActorComp.LastActorLocation)) / deltaSeconds > 30f)
		{
			CurTimeoutTime = MoveToLocationConfig.ReturnTimeoutFailed.Value;
			return;
		}
		CurTimeoutTime -= deltaSeconds;
		if (CurTimeoutTime <= 0f)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", PbDataId);
			buffer[1] = ("EntityId", ((ObjectBase)Entity).Id);
			buffer[2] = ("超时时限", MoveToLocationConfig.ReturnTimeoutFailed);
			instance.Warn((ELogModule)97, (ELogAuthor)43, "检测到移动行为不符合预期,持续卡住超时,返回移动失败", (ReadOnlySpan<(string, object)>)buffer);
			MoveEnd(ELevelEventState.Failure);
		}
	}

	protected bool UpdateMoveToDirection()
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		UpdateCurrentTargetVector();
		if (CheckExceedTargetPoint())
		{
			return true;
		}
		DirectionVector.Normalize(9.99999993922529E-09);
		if (StateComp != null && StateComp.PositionState == ECharPositionState.Climb)
		{
			CacheQuat.DeepCopy(ActorComp.ActorQuatProxy);
			CacheQuat.Inverse(CacheQuat);
			CacheQuat.RotateVector(DirectionVector, DirectionVector);
			double x = DirectionVector.X;
			DirectionVector.X = DirectionVector.Z;
			DirectionVector.Z = x;
			ActorComp.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(DirectionVector), clearGravityDirect: false, EInputDirectSpace.Relative);
			return false;
		}
		float? turnSpeed = MoveToLocationConfig.TurnSpeed;
		Entity? entity = Entity;
		float? overrideTurnSpeed = turnSpeed * (float)((entity == null) ? 1 : entity.GetTickInterval());
		ActorComp.SetOverrideTurnSpeed(overrideTurnSpeed);
		if (StateComp != null && StateComp.MoveState == ECharMoveState.Walk)
		{
			MoveToPointConfig? moveToLocationConfig = MoveToLocationConfig;
			if (moveToLocationConfig == null || moveToLocationConfig.IsForward != true)
			{
				if (MoveToLocationConfig.FaceToPosition != null)
				{
					CacheVector3.DeepCopy(MoveToLocationConfig.FaceToPosition);
					CacheVector3.SubtractionEqual(ActorComp.ActorLocationProxy);
				}
				AiControllerLibrary.InputNearestDirection(ActorComp, DirectionVector, CacheQuat, CacheVector2, MoveToLocationConfig.TurnSpeed.Value, MoveToLocationConfig.UseNearestDirection == true, (MoveToLocationConfig.FaceToPosition != null) ? CacheVector3 : null);
				return false;
			}
		}
		AiControllerLibrary.TurnToDirect(ActorComp, DirectionVector, overrideTurnSpeed.Value, MoveToLocationConfig.IsFly == true);
		ActorComp.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(ActorComp.ActorForwardProxy));
		return false;
	}

	public void StopMove(string? context = null)
	{
		if (MoveToLocationConfig != null)
		{
			Clear();
			ActorComp.ClearInput();
			MoveToLocationConfig?.Clear();
			MoveToLocationConfig = null;
			Action? onStopped = OnStopped;
			OnStopped = null;
			onStopped?.Invoke();
		}
	}

	public void MoveEnd(ELevelEventState state)
	{
		MoveToLocationConfig?.HasNextPoint();
		bool? flag = MoveToLocationConfig?.UpdateNextPoint();
		if (state == ELevelEventState.Success && flag == true)
		{
			CurTimeoutTime = MoveToLocationConfig.ReturnTimeoutFailed.GetValueOrDefault();
			ResetInputAndVelocity();
			return;
		}
		Action<ELevelEventState>[] array = MoveToLocationConfig?.CallbackList?.ToArray();
		if (state == ELevelEventState.Success)
		{
			ActorComp.SetActorVelocity(Vector.ZeroVectorProxy);
		}
		StopMove();
		if (array != null)
		{
			Action<ELevelEventState>[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i]?.Invoke(state);
			}
		}
	}

	private void UpdateMoveToLocationConfig(IMoveToPointConfig config)
	{
		StartMoveLocation.DeepCopy(ActorComp.ActorLocationProxy);
		if (config is MoveToPointConfig moveToLocationConfig)
		{
			MoveToLocationConfig = moveToLocationConfig;
		}
		else if (MoveToLocationConfig != null)
		{
			MoveToLocationConfig.DeepCopy(config);
		}
		else
		{
			MoveToLocationConfig = new MoveToPointConfig(config, PointCacheVector);
		}
		CurTimeoutTime = MoveToLocationConfig.ReturnTimeoutFailed.Value;
	}

	private void Clear()
	{
		CurTimeoutTime = 0f;
		StartMoveLocation.Reset();
		LastPatrolPoint.Reset();
	}

	private void UpdateCurrentTargetVector()
	{
		if (MoveToLocationConfig.UpdateTargetPosition())
		{
			StartMoveLocation.DeepCopy(ActorComp.ActorLocationProxy);
		}
		DirectionVector.DeepCopy(MoveToLocationConfig.Position);
		DirectionVector.SubtractionEqual(ActorComp.ActorLocationProxy);
		CurrentToTargetVector.DeepCopy(DirectionVector);
		BaseUnifiedStateComponent? stateComp = StateComp;
		if (stateComp != null && stateComp.PositionState == ECharPositionState.Climb)
		{
			CacheVector.DeepCopy(DirectionVector);
			double num = CacheVector.DotProduct(ActorComp.ActorForwardProxy);
			CacheVector.DeepCopy(ActorComp.ActorForwardProxy);
			CacheVector.MultiplyEqual(num);
			CacheVector.UnaryNegation(CacheVector);
			CacheVector.AdditionEqual(DirectionVector);
			DirectionVector.DeepCopy(CacheVector);
		}
		else if (MoveToLocationConfig.IsFly != true)
		{
			GravityUtils.Instance.SetZnInGravityForActor(ActorComp, DirectionVector, 0.0);
		}
		CurrentDistance = (float)((MoveToLocationConfig.IsFly.HasValue && MoveToLocationConfig.IsFly.Value) ? CurrentToTargetVector.Size() : ((double)(float)Math.Sqrt(GravityUtils.Instance.GetPlanarSizeSquared2dForActor(ActorComp, CurrentToTargetVector))));
	}

	private bool CheckExceedTargetPoint()
	{
		if ((double)CurrentDistance <= MoveToLocationConfig.Distance)
		{
			return true;
		}
		MoveToLocationConfig.Position.Subtraction(StartMoveLocation, CacheVector);
		CacheVector2.DeepCopy(CurrentToTargetVector);
		if (MoveToLocationConfig.IsFly != true)
		{
			GravityUtils.Instance.SetZnInGravityForActor(ActorComp, CacheVector, 0.0);
			GravityUtils.Instance.SetZnInGravityForActor(ActorComp, CacheVector2, 0.0);
		}
		double num = CacheVector2.DotProduct(CacheVector);
		if (num < 0.0)
		{
			UpdateLastActorLocation();
		}
		return num < 0.0;
	}

	private void UpdateMoveStateAndSpeed()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		BaseMoveComponent component = Entity.GetComponent<BaseMoveComponent>();
		if (component == null)
		{
			return;
		}
		float? moveSpeed = MoveToLocationConfig.MoveSpeed;
		if (MoveToLocationConfig.IsFly == true)
		{
			ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
			{
				Mode = (EMovementMode)5,
				Context = "[MoveToLocation.UpdateMoveStateAndSpeed]"
			});
			if (moveSpeed.HasValue)
			{
				component.SetMaxSpeed(moveSpeed.Value);
			}
			return;
		}
		if (moveSpeed.HasValue)
		{
			component.SetMaxSpeed(moveSpeed.Value);
		}
		ECharMoveState? moveState = MoveToLocationConfig.MoveState;
		if (moveState.HasValue)
		{
			StateComp.SetMoveState(moveState.Value);
		}
	}

	private void UpdateLastActorLocation()
	{
		MoveToLocationConfig.UpdateTargetPosition();
		LastPatrolPoint.DeepCopy(MoveToLocationConfig.Position);
	}

	private void ResetLastPatrolPoint(float deltaSeconds)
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
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (MoveToLocationConfig.IsFly == true)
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

	private bool ResetLastPointCondition()
	{
		if (LastPatrolPoint.Size() < 1.0)
		{
			return false;
		}
		if (GravityUtils.Instance.GetDistSquared2dForActor(ActorComp, LastPatrolPoint, ActorComp.ActorLocationProxy) < MathUtils.Instance.Square(MoveToLocationConfig.Distance.Value + 10.0))
		{
			LastPatrolPoint.Set(0.0, 0.0, 0.0);
			return false;
		}
		return true;
	}

	private void ResetInputAndVelocity()
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		CacheVector.DeepCopy(MoveToLocationConfig.Position);
		CacheVector.SubtractionEqual(ActorComp.ActorLocationProxy);
		MoveToPointConfig? moveToLocationConfig = MoveToLocationConfig;
		if (moveToLocationConfig == null || moveToLocationConfig.IsFly != true)
		{
			GravityUtils.Instance.SetZnInGravityForActor(ActorComp, CacheVector, 0.0);
		}
		CacheVector.Normalize(9.99999993922529E-09);
		ActorComp?.ClearInput();
		ActorComp?.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(CacheVector));
		double num = ActorComp.ActorVelocityProxy.Size();
		CacheVector.MultiplyEqual(num);
		ActorComp.ActorVelocityProxy.Set(CacheVector.X, CacheVector.Y, CacheVector.Z);
	}

	private bool ShouldForceResetForLargeDelta(float deltaSeconds)
	{
		MoveToPointConfig moveToLocationConfig = MoveToLocationConfig;
		if (moveToLocationConfig == null || moveToLocationConfig.ForceResetOnLargeDelta != true || moveToLocationConfig.ReferencePosition == null)
		{
			return false;
		}
		if (LastPatrolPoint.Size() >= 1.0)
		{
			return false;
		}
		if ((double)CurrentDistance <= moveToLocationConfig.Distance + 10.0)
		{
			return false;
		}
		Entity? entity = Entity;
		if (((entity == null) ? 1 : entity.GetTickInterval()) <= 1 && deltaSeconds < 0.18f)
		{
			return false;
		}
		if ((float)Math.Sqrt(GravityUtils.Instance.GetDistSquared2dForActor(ActorComp, ActorComp.ActorLocationProxy, ActorComp.LastActorLocation)) < (float)(moveToLocationConfig.LargeDeltaResetMinMove ?? 120))
		{
			return false;
		}
		return true;
	}

	private void DrawDebug()
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		if (MoveToLocationConfig == null || !GlobalData.IsPlayInEditor)
		{
			return;
		}
		if (!RandomColor.HasValue)
		{
			RandomColor = new FLinearColor((float)((!(new Random().NextDouble() > 0.5)) ? 1 : 0), (float)((!(new Random().NextDouble() > 0.5)) ? 1 : 0), (float)((!(new Random().NextDouble() > 0.5)) ? 1 : 0), 0f);
		}
		int num = 10;
		int num2 = 30;
		MoveToPointConfig moveToLocationConfig = MoveToLocationConfig;
		UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, ActorComp.ActorLocation, (float)num2, num, RandomColor, 0f, 0f);
		UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, MoveToLocationConfig.Position.ToUeVector(false), (float)num2, num, RandomColor, 0f, 0f);
		if (moveToLocationConfig.NextMovePointConfig != null)
		{
			for (int i = 0; i < moveToLocationConfig.NextMovePointConfig.Size; i++)
			{
				UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, moveToLocationConfig.NextMovePointConfig.Get(i).ToUeVector(false), (float)num2, num, RandomColor, 0f, 0f);
			}
		}
	}
}
