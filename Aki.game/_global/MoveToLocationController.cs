using System;
using System.Collections.Generic;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Data.Level.AssistedWalk;
using AkiClient.Game.Aki.Data.Level.AttachMove;
using AkiClient.Game.Aki.Data.Level.KeepFollowing;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move.AssistedWalk;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move.AttachMove;
using CSharpScript.Typing;
using Google.Protobuf;
using UnrealEngine;
using UnrealEngine.Extension;

public class MoveToLocationController : IStaticVariableResetter
{
	private enum EMoveHandleKind
	{
		None,
		MoveAlongPath,
		MoveToLocation,
		NavigateMoveToLocation,
		KeepFollowing,
		KeepFollowingSpline,
		AttachMove
	}

	private static int? IS_WITH_EDITOR;

	private const int ASYNC_INTERVAL = 5;

	private const float ASYNC_RATIO = 0.01f;

	private const float ASYNC_MIN_INTERVAL = 0.25f;

	public static bool DebugDraw;

	private readonly Queue<Vector> CacheQueue = new Queue<Vector>(4);

	private MoveToLocation? MoveToLocationLogicInternal;

	private BaseMoveCharacter? MoveAlongPathLogicInternal;

	private KeepFollowingMoveLogic? KeepFollowingMoveLogicInternal;

	private AttachMoveLogic? AttachMoveLogicInternal;

	private readonly Entity? Entity;

	private readonly CharacterActorComponent? ActorComp;

	private readonly BaseUnifiedStateComponent? StateComp;

	private int LastMoveHandleId;

	private int CurrentMoveHandleId;

	private EMoveHandleKind CurrentMoveKind;

	private static Vector CacheVector;

	private bool AutoSyncEnabled;

	private int AutoSyncInterval = 5;

	private float AutoSyncRatio = 0.01f;

	private float AutoSyncTimer;

	private readonly Vector AutoSyncLastLocation = Vector.Create();

	private bool AutoSyncLastLocationValid;

	private static List<Vector> CacheMovePath;

	private BaseMoveCharacter MoveAlongPathLogic
	{
		get
		{
			if (MoveAlongPathLogicInternal == null)
			{
				MoveAlongPathLogicInternal = new BaseMoveCharacter();
				MoveAlongPathLogicInternal.Init(((EntityComponent)ActorComp).Entity);
			}
			return MoveAlongPathLogicInternal;
		}
	}

	private MoveToLocation MoveToLocationLogic
	{
		get
		{
			if (MoveToLocationLogicInternal == null)
			{
				MoveToLocationLogicInternal = new MoveToLocation();
				MoveToLocationLogicInternal.Init(((EntityComponent)ActorComp).Entity);
			}
			return MoveToLocationLogicInternal;
		}
	}

	private KeepFollowingMoveLogic KeepFollowingMoveLogic
	{
		get
		{
			if (KeepFollowingMoveLogicInternal == null)
			{
				KeepFollowingMoveLogicInternal = new KeepFollowingMoveLogic();
				KeepFollowingMoveLogicInternal.Init(((EntityComponent)ActorComp).Entity);
			}
			return KeepFollowingMoveLogicInternal;
		}
	}

	static MoveToLocationController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public MoveToLocationController(Entity entity)
	{
		Entity = entity;
		ActorComp = entity.GetComponent<CharacterActorComponent>();
		StateComp = entity.GetComponent<BaseUnifiedStateComponent>();
	}

	public void UpdateMove(float deltaSeconds)
	{
		BaseMoveCharacter moveAlongPathLogic = MoveAlongPathLogic;
		if (moveAlongPathLogic != null && moveAlongPathLogic.IsRunning)
		{
			MoveAlongPathLogic?.UpdateMove(deltaSeconds);
		}
		else if (MoveToLocationLogic?.GetCurrentMoveToLocation() != null)
		{
			MoveToLocationLogic?.UpdateMove(deltaSeconds);
		}
		else if (KeepFollowingMoveLogic.IsMoving())
		{
			KeepFollowingMoveLogic.UpdateMove(deltaSeconds);
		}
		else
		{
			AttachMoveLogic? attachMoveLogicInternal = AttachMoveLogicInternal;
			if (attachMoveLogicInternal != null && attachMoveLogicInternal.IsMoving())
			{
				AttachMoveLogicInternal.UpdateMove(deltaSeconds);
			}
		}
		UpdateAutoSync(deltaSeconds);
	}

	public bool IsMoving()
	{
		if (!KeepFollowingMoveLogic.IsMoving())
		{
			AttachMoveLogic? attachMoveLogicInternal = AttachMoveLogicInternal;
			if (attachMoveLogicInternal == null || !attachMoveLogicInternal.IsMoving())
			{
				BaseMoveCharacter moveAlongPathLogic = MoveAlongPathLogic;
				if (moveAlongPathLogic == null || !moveAlongPathLogic.IsRunning)
				{
					return MoveToLocationLogic?.GetCurrentMoveToLocation() != null;
				}
			}
		}
		return true;
	}

	public void StopMoveWithCallback(ELevelEventState result, string? context = null)
	{
		BaseMoveCharacter moveAlongPathLogic = MoveAlongPathLogic;
		if (moveAlongPathLogic != null && moveAlongPathLogic.IsRunning)
		{
			MoveAlongPathLogic.MoveEnd(result);
		}
		if (MoveToLocationLogic?.GetCurrentMoveToLocation() != null)
		{
			MoveToLocationLogic.MoveEnd(result);
		}
		if (KeepFollowingMoveLogic.IsMoving())
		{
			KeepFollowingMoveLogic.MoveEnd(result);
		}
		AttachMoveLogic? attachMoveLogicInternal = AttachMoveLogicInternal;
		if (attachMoveLogicInternal != null && attachMoveLogicInternal.IsMoving())
		{
			AttachMoveLogicInternal.StopMoveWithCallback(result);
		}
		ClearCurrentMoveHandle(context);
	}

	public void StopMove(string? context = null)
	{
		BaseMoveCharacter moveAlongPathLogic = MoveAlongPathLogic;
		if (moveAlongPathLogic != null && moveAlongPathLogic.IsRunning)
		{
			MoveAlongPathLogic.StopMove();
		}
		if (MoveToLocationLogic?.GetCurrentMoveToLocation() != null)
		{
			MoveToLocationLogic.StopMove();
		}
		if (KeepFollowingMoveLogic.IsMoving())
		{
			KeepFollowingMoveLogic.StopMove();
		}
		AttachMoveLogic? attachMoveLogicInternal = AttachMoveLogicInternal;
		if (attachMoveLogicInternal != null && attachMoveLogicInternal.IsMoving())
		{
			AttachMoveLogicInternal.StopMove();
		}
		ClearCurrentMoveHandle(context);
	}

	public void Dispose()
	{
		MoveAlongPathLogicInternal?.Dispose();
		MoveToLocationLogicInternal?.Dispose();
		KeepFollowingMoveLogicInternal?.Dispose();
		AttachMoveLogicInternal?.Dispose();
		DisableAutoSync();
		ClearCurrentMoveHandle("Dispose");
	}

	public Vector? GetCurrentToLocation()
	{
		BaseMoveCharacter moveAlongPathLogic = MoveAlongPathLogic;
		if (moveAlongPathLogic != null && moveAlongPathLogic.IsRunning)
		{
			return MoveAlongPathLogic.CurrentToLocation;
		}
		if (MoveToLocationLogic?.GetLastMoveToLocation() != null)
		{
			return MoveToLocationLogic.GetLastMoveToLocation();
		}
		return null;
	}

	public void EnableAutoSync(int interval = 5, float ratio = 0.01f)
	{
		AutoSyncEnabled = true;
		AutoSyncInterval = interval;
		AutoSyncRatio = ratio;
		AutoSyncTimer = interval;
		AutoSyncLastLocationValid = false;
	}

	public void DisableAutoSync()
	{
		AutoSyncEnabled = false;
		AutoSyncTimer = 0f;
		AutoSyncLastLocationValid = false;
	}

	private void UpdateAutoSync(float deltaSeconds)
	{
		if (!AutoSyncEnabled)
		{
			return;
		}
		if (AutoSyncTimer < 0f)
		{
			PushMoveInfo();
			AutoSyncTimer = AutoSyncInterval;
			return;
		}
		Vector actorLocationProxy = ActorComp.ActorLocationProxy;
		float num = 0f;
		if (AutoSyncLastLocationValid && deltaSeconds > 0f)
		{
			CacheVector.DeepCopy(actorLocationProxy);
			CacheVector.SubtractionEqual(AutoSyncLastLocation);
			num = (float)(CacheVector.Size() / (double)deltaSeconds);
		}
		AutoSyncLastLocation.DeepCopy(actorLocationProxy);
		AutoSyncLastLocationValid = true;
		float num2 = Math.Min((float)AutoSyncInterval / 0.25f, Math.Max(1f, num * AutoSyncRatio));
		AutoSyncTimer -= deltaSeconds * num2;
	}

	public void PushMoveInfo()
	{
		int entityTypeByEntity = WorldFunctionLibrary.GetEntityTypeByEntity(((ObjectBase)((EntityComponent)ActorComp).Entity).Id);
		if (entityTypeByEntity == 1)
		{
			PushNpcMoveInfoWithPointPos();
		}
		if (entityTypeByEntity == 2)
		{
			PushMonsterMoveInfoWithPointPos();
		}
	}

	private void PushNpcMoveInfoWithPointPos()
	{
		EntitySimplyMoveInfo val = EntitySimplyMoveInfo.Create();
		val.EntityId = MathUtils.Instance.NumberToLong(ActorComp.CreatureData.GetCreatureDataId());
		val.Location = Vector.Create();
		val.Location.X = (float)ActorComp.ActorLocationProxy.X;
		val.Location.Y = (float)ActorComp.ActorLocationProxy.Y;
		val.Location.Z = (float)ActorComp.ActorLocationProxy.Z;
		val.Rotation = Rotator.Create();
		val.Rotation.Pitch = ActorComp.ActorRotationProxy.Pitch;
		val.Rotation.Yaw = ActorComp.ActorRotationProxy.Yaw;
		val.Rotation.Roll = ActorComp.ActorRotationProxy.Roll;
		EntitySimplyMoveInfoPackagePush val2 = EntitySimplyMoveInfoPackagePush.Create();
		val2.MoveInfos.Add(val);
		Net.Instance.Send((EPushMessageId)23337, (IMessage)(object)val2);
	}

	private void PushMonsterMoveInfoWithPointPos()
	{
		CharacterMovementSyncComponent component = ((EntityComponent)ActorComp).Entity.GetComponent<CharacterMovementSyncComponent>();
		MoveReplaySample currentMoveSample = component.GetCurrentMoveSample();
		currentMoveSample.Location = Vector.Create();
		currentMoveSample.Location.X = (float)ActorComp.ActorLocationProxy.X;
		currentMoveSample.Location.Y = (float)ActorComp.ActorLocationProxy.Y;
		currentMoveSample.Location.Z = (float)ActorComp.ActorLocationProxy.Z;
		component.PendingMoveInfos.Add(currentMoveSample);
		MovePackagePush val = MovePackagePush.Create();
		val.SceneOwnerId = (GameModeModel.Instance.IsMulti ? OnlineModel.Instance.OwnerId : CreatureModel.Instance.GetPlayerId());
		val.MovingEntities.Add(component.CollectPendingMoveInfos());
		Net.Instance.Send((EPushMessageId)18855, (IMessage)(object)val);
	}

	public void GetFollowingPosition(Vector out_, CharacterActorComponent leader)
	{
		KeepFollowingMoveLogic?.GetTargetFollowingPosition(out_, leader);
	}

	private int CreateMoveHandle(EMoveHandleKind kind, string? context = null)
	{
		CheckStopMontage();
		_ = CurrentMoveHandleId;
		_ = CurrentMoveKind;
		LastMoveHandleId++;
		CurrentMoveHandleId = LastMoveHandleId;
		CurrentMoveKind = kind;
		return CurrentMoveHandleId;
	}

	public int GetCurrentMoveHandleId()
	{
		return CurrentMoveHandleId;
	}

	public bool StopMoveByHandleId(int handleId, string? context = null)
	{
		if (handleId <= 0)
		{
			return false;
		}
		if (CurrentMoveHandleId != handleId)
		{
			return false;
		}
		StopMove(context);
		return true;
	}

	private void ClearCurrentMoveHandle(string? reason = null)
	{
		if (CurrentMoveHandleId != 0)
		{
			CurrentMoveHandleId = 0;
			CurrentMoveKind = EMoveHandleKind.None;
		}
	}

	public int StartKeepFollowingWithDataAsset(CharacterActorComponent leader, BP_KeepFollowingConfig_C da, EHandType? handType = null, bool followingOnce = false, Action<ELevelEventState>? onFinish = null, (double X, double Y)? walkOffset = null)
	{
		int result = CreateMoveHandle(EMoveHandleKind.KeepFollowing);
		KeepFollowingMoveLogic.StartKeepFollowingWithDataAsset(leader, da, handType, followingOnce, onFinish, walkOffset);
		return result;
	}

	public int StartKeepFollowingWithDataAssetPath(CharacterActorComponent leader, string daPath, EHandType? handType = null, bool followingOnce = false, Action<ELevelEventState>? onFinish = null, (double X, double Y)? walkOffset = null)
	{
		int result = CreateMoveHandle(EMoveHandleKind.KeepFollowing);
		KeepFollowingMoveLogic.StartKeepFollowingWithDataAssetPath(leader, daPath, handType, followingOnce, onFinish, walkOffset);
		return result;
	}

	public int StartSplineKeepFollowingWithDataAssetPath(CharacterActorComponent leader, string daPath, SplineDistanceParams param, Action<ELevelEventState>? onFinish = null)
	{
		int result = CreateMoveHandle(EMoveHandleKind.KeepFollowingSpline);
		KeepFollowingMoveLogic.StartKeepFollowingWithDataAssetPath(leader, daPath, null, followingOnce: false, onFinish);
		KeepFollowingMoveLogic.SetSplineDistanceParam(param);
		return result;
	}

	public void StopKeepHoldingHands()
	{
		KeepFollowingMoveLogic.StopMove();
		if (CurrentMoveKind == EMoveHandleKind.KeepFollowing || CurrentMoveKind == EMoveHandleKind.KeepFollowingSpline)
		{
			ClearCurrentMoveHandle("StopKeepHoldingHands");
		}
	}

	public bool IsAttachMoving()
	{
		return AttachMoveLogicInternal?.IsMoving() ?? false;
	}

	public int StartAttachMoveWithData(CharacterActorComponent leader, BP_AttachMoveConfig_C data, Action? endCallback = null)
	{
		int result = CreateMoveHandle(EMoveHandleKind.AttachMove);
		AttachMoveLogic? attachMoveLogicInternal = AttachMoveLogicInternal;
		if (attachMoveLogicInternal != null && attachMoveLogicInternal.IsMoving())
		{
			AttachMoveLogicInternal.StopMove();
		}
		AttachMoveLogicInternal = new AttachMoveLogic();
		AttachMoveLogicInternal.StartHelpedAttachMoveWithData(((EntityComponent)ActorComp).Entity, leader, data, endCallback);
		return result;
	}

	public void StopAttachMove()
	{
		AttachMoveLogicInternal?.StopMove();
		AttachMoveLogicInternal = null;
		if (CurrentMoveKind == EMoveHandleKind.AttachMove)
		{
			ClearCurrentMoveHandle("StopAttachMove");
		}
	}

	public void StartAssistedWalk()
	{
		AttachMoveLogicInternal?.StartAssistedWalk();
	}

	public void EnterAssistedWalkIdle()
	{
		AttachMoveLogicInternal?.EnterAssistedWalkIdle();
	}

	public void EnterAssistedWalking()
	{
		AttachMoveLogicInternal?.EnterAssistedWalking();
	}

	public void LeftAssistedWalking()
	{
		AttachMoveLogicInternal?.LeftAssistedWalking();
	}

	public int StartAssistedWalkWithData(CharacterActorComponent leader, BP_AssistedWalkConfig_C data, Action? endCallback = null, bool waitAnim = true)
	{
		int result = CreateMoveHandle(EMoveHandleKind.AttachMove);
		AttachMoveLogic? attachMoveLogicInternal = AttachMoveLogicInternal;
		if (attachMoveLogicInternal != null && attachMoveLogicInternal.IsMoving())
		{
			AttachMoveLogicInternal.StopMove();
		}
		((AssistedWalkFollowerLogic)(AttachMoveLogicInternal = new AssistedWalkFollowerLogic())).StartHelpedAssistedWalkWithData(((EntityComponent)ActorComp).Entity, leader, data, endCallback, waitAnim);
		return result;
	}

	public int StartLeaderAssistedWalkWithData(BP_AssistedWalkConfig_C data, Action? endCallback = null, bool waitAnim = true)
	{
		int result = CreateMoveHandle(EMoveHandleKind.AttachMove);
		AttachMoveLogic? attachMoveLogicInternal = AttachMoveLogicInternal;
		if (attachMoveLogicInternal != null && attachMoveLogicInternal.IsMoving())
		{
			AttachMoveLogicInternal.StopMove();
		}
		((AssistedWalkLeaderLogic)(AttachMoveLogicInternal = new AssistedWalkLeaderLogic())).StartLeaderAssistedWalkWithData(((EntityComponent)ActorComp).Entity, data, endCallback, waitAnim);
		return result;
	}

	public void StopAssistedWalk()
	{
		StopAttachMove();
	}

	public int MoveAlongPath(MoveCharacterConfig config, string? context = null)
	{
		if (IsMoving())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", ActorComp?.CreatureData.GetPbDataId());
			buffer[1] = ("Actor", ActorComp?.Owner);
			buffer[2] = ("IsRunning", IsMovingAlongPath());
			instance.Warn((ELogModule)83, (ELogAuthor)51, "[BaseMoveComponent.MoveAlongPath]正在移动中，停止当前移动", (ReadOnlySpan<(string, object)>)buffer);
			StopMove(context);
		}
		int result = CreateMoveHandle(EMoveHandleKind.MoveAlongPath, context);
		MoveAlongPathLogic.MoveAlongPath(config);
		return result;
	}

	public bool IsMovingAlongPath()
	{
		return MoveAlongPathLogic?.IsRunning ?? false;
	}

	public void StopMoveAlongPath()
	{
		MoveAlongPathLogic?.StopMove();
		if (CurrentMoveKind == EMoveHandleKind.MoveAlongPath)
		{
			ClearCurrentMoveHandle("StopMoveAlongPath");
		}
	}

	public bool IsMovingToLocation()
	{
		return MoveToLocationLogic?.GetCurrentMoveToLocation() != null;
	}

	public void StopMoveToLocation(string? context = null)
	{
		MoveToLocationLogic.StopMove(context);
		if (CurrentMoveKind == EMoveHandleKind.MoveToLocation || CurrentMoveKind == EMoveHandleKind.NavigateMoveToLocation)
		{
			ClearCurrentMoveHandle(context);
		}
	}

	public MoveToLocation? GetMoveToLocationLogic()
	{
		if (MoveToLocationLogic?.GetCurrentMoveToLocation() != null)
		{
			return MoveToLocationLogic;
		}
		return null;
	}

	public void PullbackMoveToLocation()
	{
		if (MoveToLocationLogic?.GetCurrentMoveToLocation() != null)
		{
			MoveToLocationLogic?.ResetPullbackLocation();
		}
	}

	public bool MoveToLocation(IMoveToPointConfig moveConfig, bool stopMove = true, string? context = null)
	{
		if (MoveToLocationLogic == null)
		{
			return false;
		}
		Vector actorLocationProxy = ActorComp.ActorLocationProxy;
		double num = moveConfig.Distance ?? ((double)MoveToPointConfig.DefaultDistance);
		if (GravityUtils.Instance.GetDistSquared2dForActor(ActorComp, actorLocationProxy, moveConfig.Position) < num * num)
		{
			if (moveConfig.CallbackList == null || moveConfig.CallbackList.Count == 0)
			{
				return true;
			}
			foreach (Action<ELevelEventState> callback in moveConfig.CallbackList)
			{
				callback?.Invoke(ELevelEventState.Success);
			}
			return true;
		}
		if (stopMove)
		{
			ClearLastMove();
		}
		bool flag = MoveToLocationLogic.SetMoveToLocation(moveConfig);
		if (flag)
		{
			CreateMoveHandle(EMoveHandleKind.MoveToLocation, context);
		}
		return flag;
	}

	public bool NavigateMoveToLocation(IMoveToPointConfig moveConfig, bool? navFailReturn = null, bool clear = true, string? context = null)
	{
		if (MoveToLocationLogic == null)
		{
			return false;
		}
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null && actorComp.WanderDirectionType == EWanderDirectionType.LR)
		{
			moveConfig.MoveState = ECharMoveState.Walk;
		}
		Vector actorLocationProxy = ActorComp.ActorLocationProxy;
		double num = moveConfig.Distance ?? ((double)MoveToPointConfig.DefaultDistance);
		if (GravityUtils.Instance.GetDistSquared2dForActor(ActorComp, actorLocationProxy, moveConfig.Position) < num * num)
		{
			if (moveConfig.CallbackList == null || moveConfig.CallbackList.Count == 0)
			{
				return true;
			}
			foreach (Action<ELevelEventState> callback in moveConfig.CallbackList)
			{
				callback?.Invoke(ELevelEventState.Success);
			}
			return true;
		}
		BaseUnifiedStateComponent? stateComp = StateComp;
		if (stateComp != null && stateComp.PositionState == ECharPositionState.Ground)
		{
			CacheVector.DeepCopy(ActorComp.FloorLocation);
		}
		else
		{
			CacheVector.DeepCopy(actorLocationProxy);
		}
		bool navigateMoveToLocationQueue = GetNavigateMoveToLocationQueue(ActorComp, CacheVector, moveConfig.Position, CacheQueue, num);
		if (navFailReturn == true && !navigateMoveToLocationQueue)
		{
			return false;
		}
		if (clear)
		{
			ClearLastMove();
		}
		if (!CacheQueue.Empty)
		{
			moveConfig.Position.DeepCopy(CacheQueue.Pop());
			moveConfig.NextMovePointConfig = CacheQueue;
		}
		bool flag = MoveToLocationLogic.SetMoveToLocation(moveConfig);
		if (flag)
		{
			CreateMoveHandle(EMoveHandleKind.NavigateMoveToLocation, context);
		}
		return flag;
	}

	private void ClearLastMove()
	{
		if (MoveToLocationLogic?.GetCurrentMoveToLocation() != null)
		{
			MoveToLocationLogic.StopMove();
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", ActorComp.CreatureData.GetPbDataId());
			buffer[1] = ("EntityId", ((ObjectBase)((EntityComponent)ActorComp).Entity).Id);
			instance.Warn((ELogModule)95, (ELogAuthor)43, "正在移动中，停止移动。", (ReadOnlySpan<(string, object)>)buffer);
			if (CurrentMoveKind == EMoveHandleKind.MoveToLocation || CurrentMoveKind == EMoveHandleKind.NavigateMoveToLocation)
			{
				ClearCurrentMoveHandle("ClearLastMove");
			}
		}
	}

	private string GetMoveKindDesc(EMoveHandleKind kind)
	{
		return kind switch
		{
			EMoveHandleKind.None => "无", 
			EMoveHandleKind.MoveAlongPath => "MoveAlongPath", 
			EMoveHandleKind.MoveToLocation => "MoveToLocation", 
			EMoveHandleKind.NavigateMoveToLocation => "NavigateMoveToLocation", 
			EMoveHandleKind.KeepFollowing => "KeepFollowing", 
			EMoveHandleKind.KeepFollowingSpline => "KeepFollowingSpline", 
			EMoveHandleKind.AttachMove => "AttachMove", 
			_ => string.Empty, 
		};
	}

	private string GetPointsDebugText(OneOf<MoveCharacterPoint, IList<MoveCharacterPoint>> points)
	{
		if (!points.HasValue)
		{
			return string.Empty;
		}
		Vector val = null;
		if (points.IsT2)
		{
			IList<MoveCharacterPoint> asT = points.AsT2;
			if (asT.Count > 0)
			{
				val = asT[asT.Count - 1].Position;
			}
		}
		else
		{
			val = points.AsT1.Position;
		}
		return ((object)val)?.ToString() ?? string.Empty;
	}

	private void CheckStopMontage()
	{
		Entity? entity = Entity;
		((entity != null) ? entity.GetComponent<CharacterAnimationComponent>() : null)?.MontageManager.StopMontage(new IStopMontageParam
		{
			Method = EStopMethod.BlendOut,
			BlendOutTime = 0.5f
		});
	}

	private static bool GetNavigateMoveToLocationQueue(CharacterActorComponent actor, Vector start, Vector target, Queue<Vector> queue, double minDistance)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		queue.Clear();
		CacheMovePath.Clear();
		Vector actorLocationProxy = actor.ActorLocationProxy;
		if (!AiControllerLibrary.NavigationFindPath((UObject)(object)UObjectExtensions.GetWorld((UObject)(object)actor.Owner), start.ToUeVector(false), target.ToUeVector(false), CacheMovePath, true, true) || CacheMovePath.Count == 0)
		{
			return false;
		}
		if (CacheMovePath.Count > 0)
		{
			if (Vector.Dist2D(CacheMovePath[0], actorLocationProxy) > minDistance)
			{
				queue.Push(CacheMovePath[0]);
			}
			for (int i = 1; i < CacheMovePath.Count; i++)
			{
				queue.Push(CacheMovePath[i]);
			}
		}
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
		IS_WITH_EDITOR = (KuroApplication.IsWithEditor() ? new int?(1) : ((int?)null));
		CacheMovePath = new List<Vector>();
		CacheVector = Vector.Create();
	}

	public static void ResetStaticDefaultValue()
	{
		IS_WITH_EDITOR = null;
		DebugDraw = false;
		CacheMovePath = null;
		CacheVector = null;
	}
}
