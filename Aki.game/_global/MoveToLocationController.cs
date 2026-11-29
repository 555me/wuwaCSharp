using System;
using System.Collections.Generic;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Data.Level.AssistedWalk;
using AkiClient.Game.Aki.Data.Level.AttachMove;
using AkiClient.Game.Aki.Data.Level.KeepFollowing;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move.AssistedWalk;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move.AttachMove;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move.SplineOrbitFollow;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move.StrictSplineMove;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move.Utils;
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
		AttachMove,
		StrictSplineMove,
		SplineOrbitFollow
	}

	private static int? IS_WITH_EDITOR;

	private const int ASYNC_INTERVAL = 5;

	private const float ASYNC_RATIO = 0.01f;

	private const float ASYNC_MIN_INTERVAL = 0.25f;

	public static bool DebugDraw;

	private readonly Queue<Vector> CacheQueue = new Queue<Vector>(4);

	private MoveToLocation? MoveToLocationLogic;

	private BaseMoveCharacter? MoveAlongPathLogic;

	private KeepFollowingMoveLogic? KeepFollowingMoveLogic;

	private AttachMoveLogic? AttachMoveLogic;

	private StrictSplineMoveLogic? StrictSplineMoveLogic;

	private SplineOrbitFollowLogic? SplineOrbitFollowLogic;

	private SplineCurve? QuerySpline;

	private int QuerySplineId;

	private readonly Vector QueryLocation = Vector.Create();

	private bool QueryWorldClearRegistered;

	private bool IsDisposed;

	private int MoveRequestVersion;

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

	private IMoveLogic? CurrentMoveLogic
	{
		get
		{
			SplineOrbitFollowLogic? splineOrbitFollowLogic = SplineOrbitFollowLogic;
			if (splineOrbitFollowLogic == null || !splineOrbitFollowLogic.IsRunning)
			{
				StrictSplineMoveLogic? strictSplineMoveLogic = StrictSplineMoveLogic;
				if (strictSplineMoveLogic == null || !strictSplineMoveLogic.IsRunning)
				{
					BaseMoveCharacter? moveAlongPathLogic = MoveAlongPathLogic;
					if (moveAlongPathLogic == null || !moveAlongPathLogic.IsRunning)
					{
						MoveToLocation? moveToLocationLogic = MoveToLocationLogic;
						if (moveToLocationLogic == null || !moveToLocationLogic.IsRunning)
						{
							KeepFollowingMoveLogic? keepFollowingMoveLogic = KeepFollowingMoveLogic;
							if (keepFollowingMoveLogic == null || !keepFollowingMoveLogic.IsRunning)
							{
								AttachMoveLogic? attachMoveLogic = AttachMoveLogic;
								return (attachMoveLogic != null && attachMoveLogic.IsRunning) ? AttachMoveLogic : null;
							}
							return KeepFollowingMoveLogic;
						}
						return MoveToLocationLogic;
					}
					return MoveAlongPathLogic;
				}
				return StrictSplineMoveLogic;
			}
			return SplineOrbitFollowLogic;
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

	private BaseMoveCharacter GetOrCreateMoveAlongPathLogic()
	{
		if (MoveAlongPathLogic == null)
		{
			MoveAlongPathLogic = new BaseMoveCharacter();
			MoveAlongPathLogic.Init(Entity);
		}
		return MoveAlongPathLogic;
	}

	private MoveToLocation GetOrCreateMoveToLocationLogic()
	{
		if (MoveToLocationLogic == null)
		{
			MoveToLocationLogic = new MoveToLocation();
			MoveToLocationLogic.Init(Entity);
		}
		return MoveToLocationLogic;
	}

	private KeepFollowingMoveLogic GetOrCreateKeepFollowingMoveLogic()
	{
		if (KeepFollowingMoveLogic == null)
		{
			KeepFollowingMoveLogic = new KeepFollowingMoveLogic();
			KeepFollowingMoveLogic.Init(Entity);
		}
		return KeepFollowingMoveLogic;
	}

	public void UpdateMove(float deltaSeconds)
	{
		CurrentMoveLogic?.UpdateMove(deltaSeconds);
		UpdateAutoSync(deltaSeconds);
	}

	public bool IsMoving()
	{
		return CurrentMoveLogic != null;
	}

	public void StopMoveWithCallback(ELevelEventState result, string? context = null)
	{
		MoveRequestVersion++;
		(IMoveLogic, Action)[] array = CaptureRunningMoveLogics();
		for (int i = 0; i < array.Length; i++)
		{
			var (moveLogic, action) = array[i];
			if (moveLogic == null || !moveLogic.IsRunning || (object)moveLogic.OnStopped != action)
			{
				continue;
			}
			if (!(moveLogic is SplineOrbitFollowLogic splineOrbitFollowLogic))
			{
				if (!(moveLogic is StrictSplineMoveLogic strictSplineMoveLogic))
				{
					if (!(moveLogic is BaseMoveCharacter baseMoveCharacter))
					{
						if (!(moveLogic is MoveToLocation moveToLocation))
						{
							if (!(moveLogic is KeepFollowingMoveLogic keepFollowingMoveLogic))
							{
								if (moveLogic is AttachMoveLogic attachMoveLogic)
								{
									attachMoveLogic.StopMoveWithCallback(result);
								}
							}
							else
							{
								keepFollowingMoveLogic.MoveEnd(result);
							}
						}
						else
						{
							moveToLocation.MoveEnd(result);
						}
					}
					else
					{
						baseMoveCharacter.MoveEnd(result);
					}
				}
				else
				{
					strictSplineMoveLogic.MoveEnd(result);
				}
			}
			else
			{
				splineOrbitFollowLogic.MoveEnd(result);
			}
		}
	}

	public void StopMove(string? context = null)
	{
		MoveRequestVersion++;
		(IMoveLogic? Logic, Action? OnStopped)[] array = CaptureRunningMoveLogics();
		ClearCurrentMoveHandle(context);
		(IMoveLogic, Action)[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			var (moveLogic, action) = array2[i];
			if (moveLogic != null && moveLogic.IsRunning && (object)moveLogic.OnStopped == action)
			{
				moveLogic.StopMove();
			}
		}
	}

	public void Dispose()
	{
		IsDisposed = true;
		StopMove("Dispose");
		SplineOrbitFollowLogic?.Dispose();
		StrictSplineMoveLogic?.Dispose();
		MoveAlongPathLogic?.Dispose();
		MoveToLocationLogic?.Dispose();
		KeepFollowingMoveLogic?.Dispose();
		AttachMoveLogic?.Dispose();
		DisableAutoSync();
		ClearQuerySpline();
		if (QueryWorldClearRegistered)
		{
			EventSystem.Instance.Remove(EEventName.ClearWorld, (Action)ClearQuerySpline);
			QueryWorldClearRegistered = false;
		}
	}

	public Vector? GetCurrentToLocation()
	{
		SplineOrbitFollowLogic? splineOrbitFollowLogic = SplineOrbitFollowLogic;
		if (splineOrbitFollowLogic != null && splineOrbitFollowLogic.IsRunning)
		{
			return SplineOrbitFollowLogic.CurrentToLocation;
		}
		if (IsStrictSplineMoving())
		{
			return StrictSplineMoveLogic.CurrentToLocation;
		}
		if (IsMovingAlongPath())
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
		Net.Instance.Send((EPushMessageId)27962, (IMessage)(object)val2);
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
		Net.Instance.Send((EPushMessageId)26098, (IMessage)(object)val);
	}

	public void GetFollowingPosition(Vector out_, CharacterActorComponent leader)
	{
		KeepFollowingMoveLogic?.GetTargetFollowingPosition(out_, leader);
	}

	private int CreateMoveHandle(EMoveHandleKind kind, string? context = null, bool dontStopMontage = false)
	{
		if (IsDisposed)
		{
			return 0;
		}
		int moveRequestVersion = MoveRequestVersion;
		if (!dontStopMontage)
		{
			CheckStopMontage();
		}
		if (moveRequestVersion != MoveRequestVersion || IsDisposed)
		{
			return 0;
		}
		MoveRequestVersion++;
		_ = CurrentMoveHandleId;
		_ = CurrentMoveKind;
		LastMoveHandleId++;
		CurrentMoveHandleId = LastMoveHandleId;
		CurrentMoveKind = kind;
		return CurrentMoveHandleId;
	}

	private (IMoveLogic? Logic, Action? OnStopped)[] CaptureRunningMoveLogics()
	{
		return new (IMoveLogic, Action)[6]
		{
			Capture(SplineOrbitFollowLogic),
			Capture(StrictSplineMoveLogic),
			Capture(MoveAlongPathLogic),
			Capture(MoveToLocationLogic),
			Capture(KeepFollowingMoveLogic),
			Capture(AttachMoveLogic)
		};
		static (IMoveLogic? Logic, Action? OnStopped) Capture(IMoveLogic? logic)
		{
			if (logic == null || !logic.IsRunning)
			{
				return default;
			}
			return (Logic: logic, OnStopped: logic.OnStopped);
		}
	}

	private void ReleaseMoveHandle(IMoveLogic logic, int handle, string reason)
	{
		if (AttachMoveLogic == logic)
		{
			AttachMoveLogic = null;
		}
		ClearCurrentMoveHandle(reason, handle);
	}

	private Action CreateMoveStoppedCallback(IMoveLogic logic, int handle)
	{
		string reason = GetMoveKindDesc(CurrentMoveKind) + ".End";
		return () =>
		{
			ReleaseMoveHandle(logic, handle, reason);
		};
	}

	private void BindMoveHandle(IMoveLogic logic, int handle)
	{
		logic.OnStopped = CreateMoveStoppedCallback(logic, handle);
	}

	private int CompleteMoveStart(IMoveLogic logic, int handle)
	{
		if (CurrentMoveHandleId != handle)
		{
			return 0;
		}
		if (logic.IsRunning)
		{
			return handle;
		}
		logic.OnStopped = null;
		ReleaseMoveHandle(logic, handle, "StartFailed");
		return 0;
	}

	private int CompleteFollowingStart(KeepFollowingMoveLogic logic, EMoveHandleKind kind)
	{
		int num = CreateMoveHandle(kind);
		if (num == 0)
		{
			return 0;
		}
		BindMoveHandle(logic, num);
		return CompleteMoveStart(logic, num);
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
		ActorComp.MoveComp.StopMoveNew(context);
		return true;
	}

	private void ClearCurrentMoveHandle(string? reason = null, int? expectedHandle = null)
	{
		if (CurrentMoveHandleId != 0 && (!expectedHandle.HasValue || CurrentMoveHandleId == expectedHandle.Value))
		{
			CurrentMoveHandleId = 0;
			CurrentMoveKind = EMoveHandleKind.None;
		}
	}

	internal bool PrepareForNewMove(string? context = null)
	{
		if (IsDisposed)
		{
			return false;
		}
		int num = MoveRequestVersion + 1;
		StopMove(context);
		if (!IsDisposed)
		{
			return MoveRequestVersion == num;
		}
		return false;
	}

	public bool TryGetSplineDistance(int splineId, out double distance, out int pointIndex)
	{
		distance = 0.0;
		pointIndex = -1;
		if (!IsDisposed)
		{
			CharacterActorComponent? actorComp = ActorComp;
			if (actorComp != null && ((EntityComponent)actorComp).Valid)
			{
				if (CurrentMoveLogic is ISplineDistanceProvider splineDistanceProvider && splineDistanceProvider.TryGetSplineDistance(splineId, out distance) && double.IsFinite(distance) && distance >= 0.0)
				{
					if (distance > 0.0)
					{
						SplineCurve querySpline = GetQuerySpline(splineId);
						if (querySpline == null)
						{
							return false;
						}
						float inputKeyAtDistanceAlongSpline = querySpline.GetInputKeyAtDistanceAlongSpline((float)Math.Min(distance, querySpline.GetSplineLength()));
						pointIndex = querySpline.GetNearestPositionIndexAtInputKey(inputKeyAtDistanceAlongSpline);
					}
					return true;
				}
				return TryGetClosestSplineDistance(splineId, out distance, out pointIndex);
			}
		}
		return false;
	}

	public bool TryGetClosestSplineDistance(int splineId, out double distance, out int pointIndex)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		distance = 0.0;
		pointIndex = -1;
		if (!IsDisposed)
		{
			CharacterActorComponent? actorComp = ActorComp;
			if (actorComp != null && ((EntityComponent)actorComp).Valid && ((UnrealObject)ActorComp.Actor).IsValid())
			{
				Vector queryLocation = QueryLocation;
				FVectorDouble val = ((AActor)ActorComp.Actor).D_K2_GetActorLocation();
				queryLocation.FromUeVector(ref val);
				if (!SplineMoveUtils.IsFinite(QueryLocation))
				{
					return false;
				}
				SplineCurve querySpline = GetQuerySpline(splineId);
				if (querySpline == null)
				{
					return false;
				}
				float num = querySpline.FindInputKeyClosestToWorldLocation(QueryLocation);
				if (!float.IsFinite(num))
				{
					return false;
				}
				distance = querySpline.GetDistanceAlongSplineAtSplineInputKey(num);
				if (double.IsFinite(distance) && distance > 0.0)
				{
					pointIndex = querySpline.GetNearestPositionIndexAtInputKey(num);
				}
				if (double.IsFinite(distance))
				{
					return distance >= 0.0;
				}
				return false;
			}
		}
		return false;
	}

	private SplineCurve? GetQuerySpline(int splineId)
	{
		if (QuerySpline != null && QuerySplineId == splineId)
		{
			return QuerySpline;
		}
		SplineCurve val = SplineMoveUtils.LoadWorldSpline(splineId);
		if (val == null)
		{
			return null;
		}
		QuerySpline = val;
		QuerySplineId = splineId;
		if (!QueryWorldClearRegistered)
		{
			EventSystem.Instance.Add(EEventName.ClearWorld, (Action)ClearQuerySpline);
			QueryWorldClearRegistered = true;
		}
		return val;
	}

	private void ClearQuerySpline()
	{
		QuerySpline = null;
		QuerySplineId = 0;
	}

	public int StartSplineOrbitFollow(SplineOrbitFollowConfig config, string? context = null)
	{
		if (IsDisposed)
		{
			return 0;
		}
		SplineOrbitFollowLogic splineOrbitFollowLogic = new SplineOrbitFollowLogic();
		if (!splineOrbitFollowLogic.Prepare(Entity, config))
		{
			return 0;
		}
		if (!PrepareForNewMove(context))
		{
			splineOrbitFollowLogic.Dispose();
			return 0;
		}
		int num = CreateMoveHandle(EMoveHandleKind.SplineOrbitFollow, context);
		if (num == 0)
		{
			splineOrbitFollowLogic.Dispose();
			return 0;
		}
		SplineOrbitFollowLogic = splineOrbitFollowLogic;
		if (!splineOrbitFollowLogic.Start(num, CreateMoveStoppedCallback(splineOrbitFollowLogic, num)))
		{
			ClearCurrentMoveHandle("[SplineOrbit][Move] SplineOrbitFollow.StartFailed", num);
			return 0;
		}
		if (CurrentMoveHandleId != num || !splineOrbitFollowLogic.IsRunning)
		{
			return 0;
		}
		return num;
	}

	public bool IsKeepFollowing()
	{
		return KeepFollowingMoveLogic?.IsMoving() ?? false;
	}

	public int StartKeepFollowingWithDataAsset(CharacterActorComponent leader, BP_KeepFollowingConfig_C da, EHandType? handType = null, bool followingOnce = false, Action<ELevelEventState>? onFinish = null, (double X, double Y)? walkOffset = null)
	{
		KeepFollowingMoveLogic orCreateKeepFollowingMoveLogic = GetOrCreateKeepFollowingMoveLogic();
		if (!orCreateKeepFollowingMoveLogic.StartKeepFollowingWithDataAsset(leader, da, handType, followingOnce, onFinish, walkOffset))
		{
			return 0;
		}
		return CompleteFollowingStart(orCreateKeepFollowingMoveLogic, EMoveHandleKind.KeepFollowing);
	}

	public int StartKeepFollowingWithDataAssetPath(CharacterActorComponent leader, string daPath, EHandType? handType = null, bool followingOnce = false, Action<ELevelEventState>? onFinish = null, (double X, double Y)? walkOffset = null)
	{
		KeepFollowingMoveLogic orCreateKeepFollowingMoveLogic = GetOrCreateKeepFollowingMoveLogic();
		if (!orCreateKeepFollowingMoveLogic.StartKeepFollowingWithDataAssetPath(leader, daPath, handType, followingOnce, onFinish, walkOffset))
		{
			return 0;
		}
		return CompleteFollowingStart(orCreateKeepFollowingMoveLogic, EMoveHandleKind.KeepFollowing);
	}

	public int StartSplineKeepFollowingWithDataAssetPath(CharacterActorComponent leader, string daPath, SplineDistanceParams param, Action<ELevelEventState>? onFinish = null)
	{
		KeepFollowingMoveLogic orCreateKeepFollowingMoveLogic = GetOrCreateKeepFollowingMoveLogic();
		if (!orCreateKeepFollowingMoveLogic.StartKeepFollowingWithDataAssetPath(leader, daPath, null, followingOnce: false, onFinish))
		{
			return 0;
		}
		orCreateKeepFollowingMoveLogic.SetSplineDistanceParam(param);
		return CompleteFollowingStart(orCreateKeepFollowingMoveLogic, EMoveHandleKind.KeepFollowingSpline);
	}

	public void StopKeepHoldingHands()
	{
		EMoveHandleKind currentMoveKind = CurrentMoveKind;
		bool flag = (uint)(currentMoveKind - 4) <= 1u;
		int value = (flag ? CurrentMoveHandleId : 0);
		KeepFollowingMoveLogic?.StopMove();
		ClearCurrentMoveHandle("StopKeepHoldingHands", value);
	}

	public bool IsAttachMoving()
	{
		return AttachMoveLogic?.IsMoving() ?? false;
	}

	public int StartAttachMoveWithData(CharacterActorComponent leader, BP_AttachMoveConfig_C data, Action? endCallback = null)
	{
		if (!PrepareForNewMove())
		{
			return 0;
		}
		int num = CreateMoveHandle(EMoveHandleKind.AttachMove);
		if (num == 0)
		{
			return 0;
		}
		AttachMoveLogic attachMoveLogic = (AttachMoveLogic = new AttachMoveLogic());
		BindMoveHandle(attachMoveLogic, num);
		attachMoveLogic.StartHelpedAttachMoveWithData(((EntityComponent)ActorComp).Entity, leader, data, endCallback);
		return CompleteMoveStart(attachMoveLogic, num);
	}

	public void StopAttachMove()
	{
		int value = ((CurrentMoveKind == EMoveHandleKind.AttachMove) ? CurrentMoveHandleId : 0);
		AttachMoveLogic?.StopMove();
		ClearCurrentMoveHandle("StopAttachMove", value);
	}

	public void StartAssistedWalk()
	{
		AttachMoveLogic? attachMoveLogic = AttachMoveLogic;
		if (attachMoveLogic != null && attachMoveLogic.IsRunning)
		{
			AttachMoveLogic.StartAssistedWalk();
		}
	}

	public void EnterAssistedWalkIdle()
	{
		AttachMoveLogic? attachMoveLogic = AttachMoveLogic;
		if (attachMoveLogic != null && attachMoveLogic.IsRunning)
		{
			AttachMoveLogic.EnterAssistedWalkIdle();
		}
	}

	public void EnterAssistedWalking()
	{
		AttachMoveLogic? attachMoveLogic = AttachMoveLogic;
		if (attachMoveLogic != null && attachMoveLogic.IsRunning)
		{
			AttachMoveLogic.EnterAssistedWalking();
		}
	}

	public void LeftAssistedWalking()
	{
		AttachMoveLogic? attachMoveLogic = AttachMoveLogic;
		if (attachMoveLogic != null && attachMoveLogic.IsRunning)
		{
			AttachMoveLogic.LeftAssistedWalking();
		}
	}

	public int StartAssistedWalkWithData(CharacterActorComponent leader, BP_AssistedWalkConfig_C data, Action? endCallback = null, bool waitAnim = true)
	{
		if (!PrepareForNewMove())
		{
			return 0;
		}
		int num = CreateMoveHandle(EMoveHandleKind.AttachMove);
		if (num == 0)
		{
			return 0;
		}
		AssistedWalkFollowerLogic assistedWalkFollowerLogic = (AssistedWalkFollowerLogic)(AttachMoveLogic = new AssistedWalkFollowerLogic());
		BindMoveHandle(AttachMoveLogic, num);
		assistedWalkFollowerLogic.StartHelpedAssistedWalkWithData(((EntityComponent)ActorComp).Entity, leader, data, endCallback, waitAnim);
		return CompleteMoveStart(assistedWalkFollowerLogic, num);
	}

	public int StartLeaderAssistedWalkWithData(BP_AssistedWalkConfig_C data, Action? endCallback = null, bool waitAnim = true)
	{
		if (!PrepareForNewMove())
		{
			return 0;
		}
		int num = CreateMoveHandle(EMoveHandleKind.AttachMove);
		if (num == 0)
		{
			return 0;
		}
		AssistedWalkLeaderLogic assistedWalkLeaderLogic = (AssistedWalkLeaderLogic)(AttachMoveLogic = new AssistedWalkLeaderLogic());
		BindMoveHandle(AttachMoveLogic, num);
		assistedWalkLeaderLogic.StartLeaderAssistedWalkWithData(((EntityComponent)ActorComp).Entity, data, endCallback, waitAnim);
		return CompleteMoveStart(assistedWalkLeaderLogic, num);
	}

	public void StopAssistedWalk()
	{
		StopAttachMove();
	}

	public bool IsStrictSplineMoving()
	{
		return StrictSplineMoveLogic?.IsRunning ?? false;
	}

	public int StrictSplineMove(StrictSplineMoveConfig config, string? context = null)
	{
		Vector val = Vector.Create();
		val.DeepCopy(ActorComp.SafeActorVelocityProxy ?? Vector.ZeroVectorProxy);
		if (!PrepareForNewMove(context))
		{
			return 0;
		}
		int num = CreateMoveHandle(EMoveHandleKind.StrictSplineMove, context, config.DontStopMontage);
		if (num == 0)
		{
			return 0;
		}
		StrictSplineMoveLogic = new StrictSplineMoveLogic();
		StrictSplineMoveLogic.Init(Entity);
		StrictSplineMoveLogic.Start(config, num, val, CreateMoveStoppedCallback(StrictSplineMoveLogic, num));
		return CompleteMoveStart(StrictSplineMoveLogic, num);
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
			instance.Warn((ELogModule)85, (ELogAuthor)51, "[BaseMoveComponent.MoveAlongPath]正在移动中，停止当前移动", (ReadOnlySpan<(string, object)>)buffer);
		}
		if (!PrepareForNewMove(context))
		{
			return 0;
		}
		int num = CreateMoveHandle(EMoveHandleKind.MoveAlongPath, context);
		if (num == 0)
		{
			return 0;
		}
		BaseMoveCharacter orCreateMoveAlongPathLogic = GetOrCreateMoveAlongPathLogic();
		BindMoveHandle(orCreateMoveAlongPathLogic, num);
		orCreateMoveAlongPathLogic.MoveAlongPath(config);
		return CompleteMoveStart(orCreateMoveAlongPathLogic, num);
	}

	public bool IsMovingAlongPath()
	{
		return MoveAlongPathLogic?.IsRunning ?? false;
	}

	public void StopMoveAlongPath()
	{
		int value = ((CurrentMoveKind == EMoveHandleKind.MoveAlongPath) ? CurrentMoveHandleId : 0);
		MoveAlongPathLogic?.StopMove();
		ClearCurrentMoveHandle("StopMoveAlongPath", value);
	}

	public bool IsMovingToLocation()
	{
		return MoveToLocationLogic?.GetCurrentMoveToLocation() != null;
	}

	public void StopMoveToLocation(string? context = null)
	{
		EMoveHandleKind currentMoveKind = CurrentMoveKind;
		bool flag = (uint)(currentMoveKind - 2) <= 1u;
		int value = (flag ? CurrentMoveHandleId : 0);
		MoveToLocationLogic?.StopMove(context);
		ClearCurrentMoveHandle(context, value);
	}

	public MoveToLocation? GetMoveToLocationLogic()
	{
		if (IsMovingToLocation())
		{
			return MoveToLocationLogic;
		}
		return null;
	}

	public void PullbackMoveToLocation()
	{
		if (IsMovingToLocation())
		{
			MoveToLocationLogic.ResetPullbackLocation();
		}
	}

	public bool MoveToLocation(IMoveToPointConfig moveConfig, bool stopMove = true, string? context = null)
	{
		if (IsDisposed)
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
		if (IsDisposed || (stopMove && !PrepareForNewMove(context)))
		{
			return false;
		}
		int num2 = CreateMoveHandle(EMoveHandleKind.MoveToLocation, context);
		if (num2 == 0)
		{
			return false;
		}
		MoveToLocation orCreateMoveToLocationLogic = GetOrCreateMoveToLocationLogic();
		BindMoveHandle(orCreateMoveToLocationLogic, num2);
		bool flag = orCreateMoveToLocationLogic.SetMoveToLocation(moveConfig);
		int num3 = CompleteMoveStart(orCreateMoveToLocationLogic, num2);
		if (flag)
		{
		}
		if (flag)
		{
			return num3 != 0;
		}
		return false;
	}

	public bool NavigateMoveToLocation(IMoveToPointConfig moveConfig, bool? navFailReturn = null, bool clear = true, string? context = null)
	{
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
		if (IsDisposed || (clear && !PrepareForNewMove(context)))
		{
			return false;
		}
		if (!CacheQueue.Empty)
		{
			moveConfig.Position.DeepCopy(CacheQueue.Pop());
			moveConfig.NextMovePointConfig = CacheQueue;
		}
		int num2 = CreateMoveHandle(EMoveHandleKind.NavigateMoveToLocation, context);
		if (num2 == 0)
		{
			return false;
		}
		MoveToLocation orCreateMoveToLocationLogic = GetOrCreateMoveToLocationLogic();
		BindMoveHandle(orCreateMoveToLocationLogic, num2);
		bool flag = orCreateMoveToLocationLogic.SetMoveToLocation(moveConfig);
		int num3 = CompleteMoveStart(orCreateMoveToLocationLogic, num2);
		if (flag)
		{
		}
		if (flag)
		{
			return num3 != 0;
		}
		return false;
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
			EMoveHandleKind.StrictSplineMove => "StrictSplineMove", 
			EMoveHandleKind.SplineOrbitFollow => "SplineOrbitFollow", 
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
