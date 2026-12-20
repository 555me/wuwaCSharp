using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.SplineMoveTask;
using CSharpScript.Game.Module.Movement.Model;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.Common.Component;

public class SceneItemMoveComponent : EntityComponent
{
	private enum ERunningState
	{
		RUN,
		STOP
	}

	private enum EMoveMode
	{
		None,
		Simple,
		Spline,
		Track
	}

	private enum ETrackMode
	{
		None,
		Player
	}

	public class MoveTarget
	{
		public Vector TargetPosData = Vector.Create();

		public float MoveTime;

		public float StayTime;

		public float MaxSpeed;

		public float Acceleration;

		public MoveTarget(IVector targetPosData, float moveTime, float stayTime = 0f, float maxSpeed = -1f, float acceleration = -1f)
		{
			TargetPosData.DeepCopy(targetPosData);
			MoveTime = moveTime;
			StayTime = stayTime;
			MaxSpeed = maxSpeed;
			Acceleration = acceleration;
		}
	}

	public abstract class SceneItemSplineMoveBaseParam(USplineComponent spline)
	{
		public bool IsCycle;

		public bool IsKeepLookAt;

		public float StartDis = -1f;

		public float EndDis = -1f;

		public USplineComponent Spline = spline;

		public bool EnableSplineMoveSmoothing;

		public float ObjectLength;
	}

	public class SceneItemSplineMoveAtConstantTimeParam : SceneItemSplineMoveBaseParam
	{
		public bool IsRepeat;

		public float TimeSec;

		public UCurveFloat? TimeDisCurve;

		public float StartTimeOffset;

		public SceneItemSplineMoveAtConstantTimeParam(USplineComponent spline)
			: base(spline)
		{
		}
	}

	public class SceneItemSplineMoveAtDynamicSpeedParam(USplineComponent spline) : SceneItemSplineMoveBaseParam(spline)
	{
		public int MaxMoveTimes = -1;

		public float InitSpeed;

		public float TargetSpeed;

		public float Acceleration;
	}

	public class SceneItemSplineMoveAtDynamicSpeedEditableParam
	{
		public float? CurrentSpeed;

		public float? TargetSpeed;

		public float? Acceleration;

		public void Clear()
		{
			CurrentSpeed = null;
			TargetSpeed = null;
			Acceleration = null;
		}

		public bool Equals(SceneItemSplineMoveAtDynamicSpeedEditableParam? other)
		{
			if (other != null && CurrentSpeed == other.CurrentSpeed && TargetSpeed == other.TargetSpeed)
			{
				return Acceleration == other.Acceleration;
			}
			return false;
		}
	}

	private const string SCENEITEM_MOVE_DEBUG_KEY = "SCENEITEM_MOVE_DEBUG";

	private const float OFFSET = 100f;

	public SceneItemActorComponent? ActorComp;

	private UKuroSceneItemMoveComponent? MoveComponent;

	private SceneItemMovementSyncComponent? SyncComp;

	private SceneItemPropertyComponent? PropertyComp;

	private CreatureDataComponent? CreatureDataComp;

	private BaseTagComponent? TagComp;

	private UeSceneItemMoveTickManagerComponent? UeTickComponent;

	private EMoveMode MoveMode;

	private ETrackMode TrackMode;

	private bool IsSyncing;

	private bool ForceSyncingInternal;

	private Vector Velocity = Vector.Create();

	private List<MoveTarget> MoveTargetList = new List<MoveTarget>();

	private ERunningState CurState = ERunningState.STOP;

	private readonly Vector StartLocation = Vector.Create();

	private Vector TargetLocation = Vector.Create();

	private readonly Vector CurLocation = Vector.Create();

	private float MaxDist;

	private bool InPotral;

	private bool IsMovingPrepareCompletedInternal;

	private bool NeedTickOutside;

	private readonly List<Action<int>> OnArrivePointCallbacks = new List<Action<int>>();

	private readonly List<Action> MoveStopCallbacks = new List<Action>();

	private readonly List<Action<Entity>> MoveStopCallbacksWithEntity = new List<Action<Entity>>();

	public override Type[] Dependencies => new Type[2]
	{
		typeof(SceneItemActorComponent),
		typeof(CreatureDataComponent)
	};

	public bool IsMovingPrepareCompleted => IsMovingPrepareCompletedInternal;

	public bool IsMoving
	{
		get
		{
			if (Info.Instance.EnableForceTick)
			{
				if (MoveTargetList.Count <= 0)
				{
					return CurState == ERunningState.RUN;
				}
				return true;
			}
			if (!IsMovingPrepareCompleted)
			{
				return MoveTargetList.Count > 0;
			}
			return MoveComponent.IsMoving(false);
		}
	}

	public bool ForceSyncing
	{
		get
		{
			return ForceSyncingInternal;
		}
		set
		{
			ForceSyncingInternal = value;
			if (ForceSyncingInternal)
			{
				SyncComp?.SetEnableMovementSync(enable: true, "SceneItemMoveComponent ForceSyncing");
			}
		}
	}

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	public override bool NeedForceTickInternal => true;

	public bool IsSplineMoving()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		if (!IsMovingPrepareCompleted)
		{
			return false;
		}
		UKuroSceneItemMoveComponent? moveComponent = MoveComponent;
		if (moveComponent != null && ((UnrealObject)moveComponent).IsValid())
		{
			return (int)MoveComponent.GetSplineRunState() > 0;
		}
		return false;
	}

	public float GetDistanceAloneSpline()
	{
		if (!IsMovingPrepareCompleted)
		{
			return 0f;
		}
		return MoveComponent.GetDistanceAlongSpline();
	}

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		CreatureDataComp = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		return true;
	}

	protected override bool OnStart()
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		ActorComp = ((EntityComponent)this).Entity.GetComponent<SceneItemActorComponent>();
		SyncComp = ((EntityComponent)this).Entity.GetComponent<SceneItemMovementSyncComponent>();
		PropertyComp = ((EntityComponent)this).Entity.GetComponent<SceneItemPropertyComponent>();
		TagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		UeTickComponent = ((EntityComponent)this).Entity.GetComponent<UeSceneItemMoveTickManagerComponent>();
		SyncComp?.SetEnableMovementSync(enable: false, "SceneItemMoveComponent OnStart");
		if (CreatureDataComp == null)
		{
			return true;
		}
		if (CreatureDataComp.GetPbEntityInitData() == null)
		{
			return true;
		}
		FName groupName = ((EntityComponent)this).Entity.GameBudgetConfig.GroupName;
		Nullable dynamicFName = FNameUtil.GetDynamicFName("MoveSceneItemEntity");
		if (dynamicFName.HasValue && groupName == dynamicFName.GetValueOrDefault())
		{
			NeedTickOutside = true;
		}
		if (!Info.Instance.EnableForceTick)
		{
			UActorComponent componentByClass = ActorComp.Owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroSceneItemMoveComponent.StaticClass()));
			MoveComponent = (UKuroSceneItemMoveComponent?)(object)((componentByClass is UKuroSceneItemMoveComponent) ? componentByClass : null);
			UKuroSceneItemMoveComponent? moveComponent = MoveComponent;
			if (moveComponent == null || !((UnrealObject)moveComponent).IsValid())
			{
				AActor? owner = ActorComp.Owner;
				TSubclassOf<UActorComponent> val = TSubclassOf<UActorComponent>.op_Implicit(UKuroSceneItemMoveComponent.StaticClass());
				FTransform val2 = new FTransform();
				UActorComponent val3 = owner.AddComponentByClass(val, false, ref val2, false, default(FName));
				MoveComponent = (UKuroSceneItemMoveComponent?)(object)((val3 is UKuroSceneItemMoveComponent) ? val3 : null);
			}
			MoveComponent.Kuro_SetGravityDirect(ActorComp.ActorGravityDirectProxy.ToUeVectorOld());
			MoveComponent.SetTickingMoveEnable(false);
			AddUeArrivePointCallback(OnUeArrivePointCallback);
			AddUeMoveStopCallback(OnUeMoveStopCallback);
			if (NeedTickOutside)
			{
				((UActorComponent)MoveComponent).SetKuroOnlyTickOutside(true);
			}
			EntityHandle entityById = CreatureModel.Instance.GetEntityById(((ObjectBase)((EntityComponent)this).Entity).Id);
			if (entityById != null && !EventSystem.Instance.HasWithTarget((object)entityById, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveSelfEntity)))
			{
				EventSystem.Instance.AddWithTargetUseHoldKey<ERemoveEntityType, EntityHandle>(this, entityById, EEventName.RemoveEntity, OnRemoveSelfEntity);
			}
			if (AvoidanceModel.Instance.UseRVOAvoidance)
			{
				UKuroSceneItemMoveComponent? moveComponent2 = MoveComponent;
				FNavAvoidanceMask sceneItemAvoidanceGroupMask = AvoidanceModel.Instance.SceneItemAvoidanceGroupMask;
				moveComponent2.SetAvoidanceGroupMask(ref sceneItemAvoidanceGroupMask);
				UKuroSceneItemMoveComponent? moveComponent3 = MoveComponent;
				sceneItemAvoidanceGroupMask = AvoidanceModel.Instance.SceneItemGroupsToAvoidMask;
				moveComponent3.SetGroupsToAvoidMask(ref sceneItemAvoidanceGroupMask);
				MoveComponent.AvoidanceRadius = AvoidanceModel.Instance.SceneItemAvoidanceRadius;
				MoveComponent.SetAvoidanceEnabled(true);
			}
		}
		return true;
	}

	protected override bool OnEnd()
	{
		UKuroSceneItemMoveComponent? moveComponent = MoveComponent;
		if (moveComponent != null && ((UnrealObject)moveComponent).IsValid())
		{
			RemoveUeArrivePointCallback(OnUeArrivePointCallback);
			RemoveUeMoveStopCallback(OnUeMoveStopCallback);
		}
		EventSystem.Instance.RemoveAllTargetUseKey(this);
		ResetTrackMode();
		return true;
	}

	protected override void OnActivate()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (!Info.Instance.EnableForceTick && MoveTargetList.Count > 0)
		{
			foreach (MoveTarget moveTarget in MoveTargetList)
			{
				MoveComponent.AddMoveTarget(new FVectorDouble(moveTarget.TargetPosData.X, moveTarget.TargetPosData.Y, moveTarget.TargetPosData.Z), moveTarget.MoveTime, moveTarget.StayTime, -1f, -1f);
			}
			MoveMode = EMoveMode.Simple;
			MoveTargetList.Clear();
			MoveComponent.SetTickingMoveEnable(true);
			PropertyComp.IsMoving = true;
		}
		IsMovingPrepareCompletedInternal = true;
		int? num = CreatureDataComp?.PbMoveSplineId;
		if (num.HasValue && num.GetValueOrDefault() != 0)
		{
			OnRecvSyncSplineMoving(CreatureDataComp.PbMoveSplineId, CreatureDataComp.PbMoveSplineConfig, CreatureDataComp.PbMoveSplineSceneItemRuntimeData);
		}
	}

	private bool CheckReachTarget()
	{
		return Vector.DistSquared(StartLocation, CurLocation) >= (double)MaxDist;
	}

	protected override void OnTick(float delta)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Invalid comparison between Unknown and I4
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Invalid comparison between Unknown and I4
		if (NeedTickOutside)
		{
			UeTickComponent?.TickMovement(delta);
		}
		if (PropertyComp.IsMoving)
		{
			if (!IsMoving)
			{
				PropertyComp.IsMoving = false;
			}
			else if ((int)MoveComponent.GetSimpleRunState() == 2)
			{
				PropertyComp.IsMoving = false;
			}
		}
		else if (IsMoving && (int)MoveComponent.GetSimpleRunState() == 1)
		{
			PropertyComp.IsMoving = true;
		}
		if (IsSyncing && !IsMoving && !ForceSyncing)
		{
			IsSyncing = false;
			SceneItemMovementSyncComponent? syncComp = SyncComp;
			if (syncComp != null && syncComp.GetEnableMovementSync())
			{
				SyncComp?.SetEnableMovementSync(enable: false, "SceneItemMoveComponent MoveStop");
			}
		}
	}

	protected override void OnForceTick(float delta)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		((EntityComponent)this).OnTick(delta);
		if (CurState == ERunningState.RUN)
		{
			Velocity.Addition(ActorComp.ActorLocationProxy, CurLocation);
			if (CheckReachTarget())
			{
				ActorComp.SetActorLocation(TargetLocation.ToUeVector(false));
				CurState = ERunningState.STOP;
			}
			else
			{
				ActorComp.SetActorLocation(CurLocation.ToUeVector(false));
			}
		}
		else if (MoveTargetList != null && MoveTargetList.Count != 0)
		{
			MoveTarget moveTarget = MoveTargetList[0];
			MoveTargetList.RemoveAt(0);
			TargetLocation = Vector.Create(moveTarget.TargetPosData.X, moveTarget.TargetPosData.Y, moveTarget.TargetPosData.Z);
			if ((double)moveTarget.MoveTime <= 0.0001)
			{
				ActorComp.SetActorLocation(TargetLocation.ToUeVector(false));
				return;
			}
			StartLocation.DeepCopy(ActorComp.ActorLocationProxy);
			MaxDist = (float)Vector.DistSquared(StartLocation, TargetLocation);
			Vector val = Vector.Create();
			TargetLocation.Subtraction(StartLocation, val);
			val.Division((double)(moveTarget.MoveTime * (float)TimeUtil.Instance.InverseMillisecond / delta), val);
			Velocity = val;
			CurState = ERunningState.RUN;
		}
	}

	private void OnRemoveSelfEntity(ERemoveEntityType removeType, EntityHandle handle)
	{
		UKuroSceneItemMoveComponent? moveComponent = MoveComponent;
		if (moveComponent != null && ((UnrealObject)moveComponent).IsValid() && MoveComponent.IsMoving(true))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
			instance.Warn((ELogModule)76, (ELogAuthor)40, "当前SceneItem移动时被删除，保底停止移动", (ReadOnlySpan<(string, object)>)buffer);
			StopMove();
		}
	}

	public void AddSimpleRotation(AActor actor, Rotator beginRotator, Rotator endRotator, float time)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		MoveComponent.InitRotationData(actor, false);
		UKuroSceneItemMoveComponent? moveComponent = MoveComponent;
		FRotator val = beginRotator.ToUeRotator();
		FRotator val2 = endRotator.ToUeRotator();
		moveComponent.AddRotationStep(ref val, ref val2, time, 0f, (UCurveFloat)null);
		MoveComponent.StartRotate();
	}

	private void AddMoveTargetInternal(MoveTarget target)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		if (Info.Instance.EnableForceTick)
		{
			MoveTargetList.Add(target);
		}
		else if (!IsMovingPrepareCompleted)
		{
			MoveTargetList.Add(target);
		}
		else
		{
			Vector val = Vector.Create(target.TargetPosData.X, target.TargetPosData.Y, target.TargetPosData.Z);
			MoveComponent.AddMoveTarget(val.ToUeVector(false), target.MoveTime, target.StayTime, target.MaxSpeed, target.Acceleration);
			MoveMode = EMoveMode.Simple;
			MoveComponent.SetTickingMoveEnable(true);
			double num = Vector.Dist(val, ActorComp.ActorLocationProxy);
			if ((int)MoveComponent.GetSimpleRunState() == 0 && num > 100.0)
			{
				PropertyComp.IsMoving = true;
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("moveTargetX", target.TargetPosData.X);
		buffer[1] = ("moveTargetY", target.TargetPosData.Y);
		buffer[2] = ("moveTargetZ", target.TargetPosData.Z);
		buffer[3] = ("Time", target.MoveTime);
		instance.Info((ELogModule)85, (ELogAuthor)32, "添加路径点", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void AddMoveTarget(object targetData)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Invalid comparison between Unknown and I4
		if (InPotral)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("PbDataId", CreatureDataComp?.GetPbDataId());
			instance.Error((ELogModule)76, (ELogAuthor)32, "当前SceneItem正在巡逻中,不可再添加目标点", new ReadOnlySpan<(string, object)>(in reference));
			return;
		}
		MoveTarget moveTarget = null;
		if (targetData is MoveTarget moveTarget2)
		{
			moveTarget = moveTarget2;
		}
		else
		{
			IMoveToPoint val = (IMoveToPoint)((targetData is IMoveToPoint) ? targetData : null);
			ISceneItemMoveMotionType moveMotion = val.MoveMotion;
			float num;
			if (moveMotion == null || (int)moveMotion.Type != 1)
			{
				ISceneItemMoveMotionType moveMotion2 = val.MoveMotion;
				ISceneItemMoveMotionType obj = ((moveMotion2 is IUniformMotion) ? moveMotion2 : null);
				num = ((obj != null) ? ((IUniformMotion)obj).Time : 0f);
			}
			else
			{
				num = -1f;
			}
			float moveTime = num;
			moveTarget = new MoveTarget((IVector)(object)val.Point, moveTime);
		}
		AddMoveTargetInternal(moveTarget);
		if (GameModeModel.Instance.IsMulti)
		{
			RequestMoveToTarget(moveTarget);
		}
	}

	public (bool HasTarget, FVectorDouble Target, FVectorDouble Velocity) GetNextTarget()
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		UKuroSceneItemMoveComponent? moveComponent = MoveComponent;
		if (moveComponent == null || !((UnrealObject)moveComponent).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", CreatureDataComp?.GetPbDataId());
			buffer[1] = ("IsEntityInit", ((EntityComponent)this).Entity.IsInit);
			instance.Error((ELogModule)76, (ELogAuthor)32, "SceneItemMoveComponent不存在", (ReadOnlySpan<(string, object)>)buffer);
			return (HasTarget: false, Target: new FVectorDouble(), Velocity: new FVectorDouble());
		}
		FVectorDouble item = new FVectorDouble();
		FVectorDouble item2 = new FVectorDouble();
		return (HasTarget: MoveComponent.GetNextMoveTarget(ref item, ref item2), Target: item, Velocity: item2);
	}

	public void RequestMoveToTarget(MoveTarget target)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected Obj, but got Unknown
		SceneItemMoveTargetRequest val = SceneItemMoveTargetRequest.Create();
		val.MoveInfo = SceneItemMoveTargetInfo.Create();
		val.MoveInfo.EntityId = ActorComp.CreatureData.GetCreatureDataId();
		val.MoveInfo.Location = new Vector
		{
			X = (float)target.TargetPosData.X,
			Y = (float)target.TargetPosData.Y,
			Z = (float)target.TargetPosData.Z
		};
		val.MoveInfo.MoveTime = target.MoveTime;
		val.MoveInfo.StayTime = target.StayTime;
		val.MoveInfo.MaxSpeed = target.MaxSpeed;
		val.MoveInfo.Acceleration = target.Acceleration;
		Net.Instance.Call((ERequestMessageId)26391, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)null, 0);
	}

	public void HandleMoveToTarget(SceneItemMoveTargetNotify notify)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected Obj, but got Unknown
		MoveTarget target = new MoveTarget((IVector)new Vector
		{
			X = notify.MoveInfo.Location.X,
			Y = notify.MoveInfo.Location.Y,
			Z = notify.MoveInfo.Location.Z
		}, notify.MoveInfo.MoveTime, notify.MoveInfo.StayTime, notify.MoveInfo.MaxSpeed, notify.MoveInfo.Acceleration);
		AddMoveTargetInternal(target);
	}

	public bool StartTrackPlayer(float moveSpeed, FRotator initRotatorOffset, float angleSpeed)
	{
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null || !getCurrentEntity.Valid)
		{
			return false;
		}
		TsBaseCharacter tsBaseCharacter = ((Entity)getCurrentEntity.Entity).GetComponent<CharacterActorComponent>()?.Actor;
		if (tsBaseCharacter == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
			instance.Warn((ELogModule)76, (ELogAuthor)49, "SceneItemMoveComponent 追踪当前角色失败，当前角色Actor无效", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (!StartTrackMoveInternal((AActor)(object)tsBaseCharacter, moveSpeed, initRotatorOffset, angleSpeed))
		{
			return false;
		}
		TrackMode = ETrackMode.Player;
		if (!EventSystem.Instance.Has<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole))
		{
			EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		}
		return true;
	}

	private void OnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		if (TrackMode == ETrackMode.Player)
		{
			TsBaseCharacter tsBaseCharacter = ((Entity)newEntity.Entity).GetComponent<CharacterActorComponent>()?.Actor;
			if (tsBaseCharacter != null)
			{
				SwitchTrackTargetInternal((AActor)(object)tsBaseCharacter);
			}
		}
	}

	private void ResetTrackMode()
	{
		if (TrackMode == ETrackMode.Player)
		{
			EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
			TrackMode = ETrackMode.None;
		}
	}

	private bool StartTrackMoveInternal(AActor targetActor, float moveSpeed, FRotator initRotatorOffset, float angleSpeed)
	{
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		UKuroSceneItemMoveComponent? moveComponent = MoveComponent;
		if (moveComponent == null || !((UnrealObject)moveComponent).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
			instance.Error((ELogModule)76, (ELogAuthor)49, "SceneItemMoveComponent 追踪移动开始失败，MoveComponent不存在", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (!((UnrealObject)targetActor).IsValid())
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer2[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
			instance2.Warn((ELogModule)76, (ELogAuthor)49, "SceneItemMoveComponent 追踪移动开始失败，目标Actor无效", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		if (!MoveComponent.StartTrackMove(targetActor, moveSpeed, initRotatorOffset, angleSpeed))
		{
			return false;
		}
		MoveMode = EMoveMode.Track;
		PropertyComp.IsMoving = true;
		Log instance3 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
		buffer3[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
		buffer3[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
		instance3.Info((ELogModule)76, (ELogAuthor)49, "SceneItemMoveComponent 追踪移动开始", (ReadOnlySpan<(string, object)>)buffer3);
		return true;
	}

	private bool SwitchTrackTargetInternal(AActor newTargetActor)
	{
		UKuroSceneItemMoveComponent? moveComponent = MoveComponent;
		if (moveComponent == null || !((UnrealObject)moveComponent).IsValid())
		{
			return false;
		}
		if (newTargetActor == null || !((UnrealObject)newTargetActor).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
			instance.Error((ELogModule)76, (ELogAuthor)49, "SceneItemMoveComponent 切换追踪目标失败，目标Actor无效", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		return MoveComponent.SwitchTrackTarget(newTargetActor);
	}

	public void StartSplineMoveTask(ISceneItemSplineMoveTaskParam param)
	{
		if (GetCurSplineMoveTask() != null)
		{
			Log.Instance.Warn((ELogModule)76, (ELogAuthor)40, "SceneItemMoveComponent 样条移动任务未结束时开始新任务，清除旧任务", new ReadOnlySpan<(string, object)>(("EntityId", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
			SplineMoveTaskController.Instance.EndEntityTasks(((ObjectBase)((EntityComponent)this).Entity).Id);
		}
		SceneItemSplineMoveTask.Create(CreatureModel.Instance.GetEntityById(((ObjectBase)((EntityComponent)this).Entity).Id), param).StartTask();
	}

	public void SwitchSplineMoveTask(ISceneItemSplineMoveTaskParam newParam)
	{
		SceneItemSplineMoveTask curSplineMoveTask = GetCurSplineMoveTask();
		bool num = curSplineMoveTask?.IsEnableSplineMoveSync ?? false;
		bool flag = newParam?.EnableSplineMoveSync ?? false;
		if (num & flag)
		{
			Log.Instance.Info((ELogModule)76, (ELogAuthor)40, "[SceneItemMoveComponent.SwitchSplineMoveTask] 切换样条移动,新旧task都需要走样条协议同步，将使用Switch协议切换样条移动", new ReadOnlySpan<(string, object)>(("EntityId", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
			curSplineMoveTask.MarkSuppressSplineMoveSyncOnEnd();
			curSplineMoveTask.EndTask(success: false);
			StartSplineMoveTask(new SceneItemSplineMoveTaskParam
			{
				SplineId = newParam.SplineId,
				SplineMoveConfig = newParam.SplineMoveConfig,
				EnableSplineMoveSync = newParam.EnableSplineMoveSync,
				EnableMovementSync = newParam.EnableMovementSync,
				NeedMoveToStartPoint = newParam.NeedMoveToStartPoint,
				SplineMoveRuntimeData = newParam.SplineMoveRuntimeData,
				Callback = newParam.Callback,
				Context = newParam.Context,
				UseSplineMoveSyncSwitchOnStart = true
			});
		}
		else
		{
			Log.Instance.Info((ELogModule)76, (ELogAuthor)40, "[SceneItemMoveComponent.SwitchSplineMoveTask] 切换样条移动,新旧task至少有一个不走样条协议同步，将使用Stop+Start的方式切换样条移动", new ReadOnlySpan<(string, object)>(("EntityId", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
			curSplineMoveTask?.EndTask(success: false);
			StartSplineMoveTask(new SceneItemSplineMoveTaskParam
			{
				SplineId = newParam.SplineId,
				SplineMoveConfig = newParam.SplineMoveConfig,
				EnableSplineMoveSync = newParam.EnableSplineMoveSync,
				EnableMovementSync = newParam.EnableMovementSync,
				NeedMoveToStartPoint = newParam.NeedMoveToStartPoint,
				SplineMoveRuntimeData = newParam.SplineMoveRuntimeData,
				Callback = newParam.Callback,
				Context = newParam.Context,
				UseSplineMoveSyncSwitchOnStart = false
			});
		}
	}

	public SceneItemSplineMoveTask? GetCurSplineMoveTask()
	{
		SplineMoveTaskBase entityCurSplineMoveTask = SplineMoveTaskController.Instance.GetEntityCurSplineMoveTask(((ObjectBase)((EntityComponent)this).Entity).Id);
		if (entityCurSplineMoveTask == null)
		{
			return null;
		}
		return entityCurSplineMoveTask as SceneItemSplineMoveTask;
	}

	public bool StartSplineMoveAtConstantTimeImplement(SceneItemSplineMoveAtConstantTimeParam param, Action? potralEndCallback = null, bool enableMovementSync = true)
	{
		CreatureDataComponent? creatureDataComp = CreatureDataComp;
		if (creatureDataComp != null && creatureDataComp.GetRemoveState())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer[1] = ("PbDataId", CreatureDataComp.GetPbDataId());
			instance.Error((ELogModule)76, (ELogAuthor)40, "SceneItemMoveComponent 样条移动(ConstantTime)开始失败，Entity已删除", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (!MoveComponent.StartMoveWithSplineAtConstantTime(param.Spline, param.IsRepeat, param.IsCycle, param.IsKeepLookAt, param.TimeSec, param.TimeDisCurve, param.StartTimeOffset, param.StartDis, param.EndDis, param.EnableSplineMoveSmoothing, param.ObjectLength))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer2[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
			instance2.Error((ELogModule)76, (ELogAuthor)40, "SceneItemMoveComponent 样条移动(ConstantTime)开始失败", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		InPotral = true;
		IsSyncing = enableMovementSync;
		SyncComp?.SetEnableMovementSync(enableMovementSync, "SceneItemMoveComponent StartPatrolAtConstantTime");
		MoveMode = EMoveMode.Spline;
		TagComp?.AddTag(GameplayTagDefine.EGameplayTagId["关卡.移动机关.样条移动.移动中"]);
		if (potralEndCallback != null)
		{
			Action callback = null;
			callback = () =>
			{
				RemoveStopMoveCallback(callback);
				potralEndCallback();
			};
			AddStopMoveCallback(callback);
		}
		Log instance3 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
		buffer3[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
		buffer3[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
		instance3.Info((ELogModule)76, (ELogAuthor)40, "SceneItemMoveComponent 样条移动(ConstantTime)开始", (ReadOnlySpan<(string, object)>)buffer3);
		EventSystem.Instance.EmitWithTarget<Entity>(((EntityComponent)this).Entity, EEventName.OnSceneItemSplineMoveStarted, ((EntityComponent)this).Entity);
		return true;
	}

	public bool StartSplineMoveAtDynamicSpeedImplement(SceneItemSplineMoveAtDynamicSpeedParam param, Action? potralEndCallback = null, bool enableMovementSync = true)
	{
		CreatureDataComponent? creatureDataComp = CreatureDataComp;
		if (creatureDataComp != null && creatureDataComp.GetRemoveState())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer[1] = ("PbDataId", CreatureDataComp.GetPbDataId());
			instance.Error((ELogModule)76, (ELogAuthor)40, "SceneItemMoveComponent 样条移动(DynamicSpeed)开始失败，Entity已删除", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (!MoveComponent.StartMoveWithSplineAtDynamicSpeed(param.Spline, param.MaxMoveTimes, param.IsCycle, param.IsKeepLookAt, param.InitSpeed, param.Acceleration, param.TargetSpeed, param.StartDis, param.EndDis, param.EnableSplineMoveSmoothing, param.ObjectLength))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer2[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
			instance2.Error((ELogModule)76, (ELogAuthor)40, "SceneItemMoveComponent 样条移动(DynamicSpeed)开始失败", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		InPotral = true;
		IsSyncing = enableMovementSync;
		SyncComp?.SetEnableMovementSync(enableMovementSync, "SceneItemMoveComponent StartPatrolAtDynamicSpeed");
		MoveMode = EMoveMode.Spline;
		TagComp?.AddTag(GameplayTagDefine.EGameplayTagId["关卡.移动机关.样条移动.移动中"]);
		if (potralEndCallback != null)
		{
			Action callback = null;
			callback = () =>
			{
				RemoveStopMoveCallback(callback);
				potralEndCallback();
			};
			AddStopMoveCallback(callback);
		}
		Log instance3 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
		buffer3[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
		buffer3[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
		instance3.Info((ELogModule)76, (ELogAuthor)40, "SceneItemMoveComponent 样条移动(DynamicSpeed)开始", (ReadOnlySpan<(string, object)>)buffer3);
		EventSystem.Instance.EmitWithTarget<Entity>(((EntityComponent)this).Entity, EEventName.OnSceneItemSplineMoveStarted, ((EntityComponent)this).Entity);
		return true;
	}

	public bool UpdatePatrolAtDynamicSpeedEditableParam(SceneItemSplineMoveAtDynamicSpeedEditableParam param)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		if (!IsSplineMoving() || MoveComponent == null)
		{
			return false;
		}
		FSplineMoveDynamicSpeedData dynamicSpeedData = MoveComponent.SplineMoveData.DynamicSpeedData;
		float num = param.CurrentSpeed ?? dynamicSpeedData.CurrentSpeed;
		float num2 = param.Acceleration ?? dynamicSpeedData.Acceleration;
		float num3 = param.TargetSpeed ?? dynamicSpeedData.TargetSpeed;
		bool flag = MoveComponent.UpdateDynamicSpeedSplineMoveParams(num, num2, num3);
		if (!flag)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
			instance.Error((ELogModule)76, (ELogAuthor)40, "SceneItemMoveComponent 更新样条移动动态参数失败", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		SundryModel.Instance.GetModuleDebugLevel("SCENEITEM_MOVE_DEBUG");
		return flag;
	}

	public bool UpdateSplineMoveDistance(float newDisAlongPath)
	{
		if (!IsSplineMoving() || MoveComponent == null)
		{
			return false;
		}
		return MoveComponent.UpdateSplineMoveDistance(newDisAlongPath);
	}

	public bool UpdateSplineMoveDistanceByPos(Vector newPos)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (!IsSplineMoving() || MoveComponent == null)
		{
			return false;
		}
		return MoveComponent.UpdateSplineMoveDistanceByPosition(newPos.ToUeVector(false));
	}

	public bool UpdateSplineMoveDistanceByRuntimeData(SceneItemSplineMoveRuntimeData splineMoveRuntimeData, float tolerance = 100f)
	{
		if (!IsSplineMoving() || MoveComponent == null)
		{
			return false;
		}
		if (splineMoveRuntimeData.DistanceAloneSpline.HasValue && splineMoveRuntimeData.DistanceAloneSpline >= 0f)
		{
			if (!SceneItemSplineMoveTaskUtils.CheckSplineMoveDistanceNearlyEqual(splineMoveRuntimeData.DistanceAloneSpline.Value, MoveComponent.GetDistanceAlongSpline(), tolerance))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
				buffer[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
				buffer[2] = ("OldDistanceAlongSpline", MoveComponent.GetDistanceAlongSpline());
				buffer[3] = ("NewDistanceAlongSpline", splineMoveRuntimeData.DistanceAloneSpline);
				instance.Info((ELogModule)76, (ELogAuthor)40, "[SceneItemMoveComponent.UpdateSplineMoveDistanceByRuntimeData] 更新样条移动进度", (ReadOnlySpan<(string, object)>)buffer);
				UpdateSplineMoveDistance(splineMoveRuntimeData.DistanceAloneSpline.Value);
				return true;
			}
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
			buffer2[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer2[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
			buffer2[2] = ("OldDistanceAlongSpline", MoveComponent.GetDistanceAlongSpline());
			buffer2[3] = ("NewDistanceAlongSpline", splineMoveRuntimeData.DistanceAloneSpline);
			instance2.Info((ELogModule)76, (ELogAuthor)40, "[SceneItemMoveComponent.UpdateSplineMoveDistanceByRuntimeData] 样条移动进度相差过小，不更新", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		if (splineMoveRuntimeData.CurPos != null)
		{
			if (!SceneItemSplineMoveTaskUtils.CheckSplineMoveLocationNearlyEqual(ActorComp.ActorLocationProxy, splineMoveRuntimeData.CurPos, tolerance))
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer3 = default;
				buffer3[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
				buffer3[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
				buffer3[2] = ("OldPos", ActorComp.ActorLocationProxy);
				buffer3[3] = ("NewPos", splineMoveRuntimeData.CurPos);
				instance3.Info((ELogModule)76, (ELogAuthor)40, "[SceneItemMoveComponent.UpdateSplineMoveDistanceByRuntimeData] 更新样条移动进度", (ReadOnlySpan<(string, object)>)buffer3);
				UpdateSplineMoveDistanceByPos(splineMoveRuntimeData.CurPos);
				return true;
			}
			Log instance4 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer4 = default;
			buffer4[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer4[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
			buffer4[2] = ("OldPos", ActorComp.ActorLocationProxy);
			buffer4[3] = ("NewPos", splineMoveRuntimeData.CurPos);
			instance4.Info((ELogModule)76, (ELogAuthor)40, "[SceneItemMoveComponent.UpdateSplineMoveDistanceByRuntimeData] 样条移动进度相差过小，不更新", (ReadOnlySpan<(string, object)>)buffer4);
		}
		return false;
	}

	public bool UpdateSplineMoveRotationByRuntimeData(SceneItemSplineMoveRuntimeData splineMoveRuntimeData, float tolerance = (float)Math.PI / 180f)
	{
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		if (!IsSplineMoving() || MoveComponent == null)
		{
			return false;
		}
		if (splineMoveRuntimeData.CurRot != null)
		{
			MathUtils.Instance.CommonTempRotator.DeepCopy(splineMoveRuntimeData.CurRot);
			if (!SceneItemSplineMoveTaskUtils.CheckSplineMoveRotatorNearlyEqual(MathUtils.Instance.CommonTempRotator, ActorComp.ActorRotationProxy, tolerance))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
				buffer[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
				buffer[2] = ("OldRot", ActorComp.ActorRotationProxy);
				buffer[3] = ("NewRot", splineMoveRuntimeData.CurRot);
				instance.Info((ELogModule)76, (ELogAuthor)40, "[SceneItemMoveComponent.UpdateSplineMoveRotationByRuntimeData] 更新样条移动旋转", (ReadOnlySpan<(string, object)>)buffer);
				AActor owner = ((UActorComponent)MoveComponent).GetOwner();
				if (owner != null)
				{
					owner.K2_SetActorRotation(MathUtils.Instance.CommonTempRotator.ToUeRotator(), false);
				}
				return true;
			}
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
			buffer2[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer2[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
			buffer2[2] = ("OldRot", ActorComp.ActorRotationProxy);
			buffer2[3] = ("NewRot", splineMoveRuntimeData.CurRot);
			instance2.Info((ELogModule)76, (ELogAuthor)40, "[SceneItemMoveComponent.UpdateSplineMoveRotationByRuntimeData] 样条移动旋转相差过小，不更新", (ReadOnlySpan<(string, object)>)buffer2);
		}
		return false;
	}

	public Nullable GetSplineMoveDynamicSpeedData()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		UKuroSceneItemMoveComponent? moveComponent = MoveComponent;
		if (moveComponent == null || !moveComponent.IsMoving(false))
		{
			return null;
		}
		return MoveComponent.SplineMoveData.DynamicSpeedData;
	}

	public void OnRecvSyncSplineMoving(int protoSplineId, MoveSplineConfig? protoMoveSplineConfig = null, SceneItemSplineRuntimeData? protoRuntimeData = null)
	{
		ISceneItemSplineMoveConfig sceneItemSplineMoveConfig = SceneItemSplineMoveTaskUtils.CreateDefaultGeneralConfig();
		if (!SceneItemSplineMoveTaskUtils.ParseProtoSplineMoveConfigToGeneralConfig(protoSplineId, protoMoveSplineConfig, sceneItemSplineMoveConfig))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
			buffer[2] = ("SplineEntityId", protoSplineId);
			instance.Error((ELogModule)76, (ELogAuthor)40, "[SceneItemMoveComponent.OnRecvSyncSplineMoving] 解析样条移动协议中的样条移动配置失败", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		SceneItemSplineMoveRuntimeData sceneItemSplineMoveRuntimeData = SceneItemSplineMoveTaskUtils.CreateDefaultGeneralRuntimeData();
		if (!SceneItemSplineMoveTaskUtils.ParseProtoSplineMoveRuntimeDataToGeneralRuntimeData(protoRuntimeData, sceneItemSplineMoveRuntimeData))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer2[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
			buffer2[2] = ("SplineEntityId", protoSplineId);
			instance2.Error((ELogModule)76, (ELogAuthor)40, "[SceneItemMoveComponent.OnRecvSyncSplineMoving] 解析样条移动协议中的样条移动运行时数据失败", (ReadOnlySpan<(string, object)>)buffer2);
			return;
		}
		SceneItemSplineMoveTask curSplineMoveTask = GetCurSplineMoveTask();
		if (curSplineMoveTask == null)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer3 = default;
			buffer3[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer3[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
			buffer3[2] = ("SplineEntityId", protoSplineId);
			buffer3[3] = ("SplineMoveRuntimeData", sceneItemSplineMoveRuntimeData);
			buffer3[4] = ("SplineMoveConfig", sceneItemSplineMoveConfig);
			instance3.Info((ELogModule)76, (ELogAuthor)40, "[SceneItemMoveComponent.OnRecvSyncSplineMoving] 当前没有样条移动task，直接开始新的样条移动task", (ReadOnlySpan<(string, object)>)buffer3);
			StartSplineMoveTask(new SceneItemSplineMoveTaskParam
			{
				SplineId = protoSplineId,
				SplineMoveConfig = sceneItemSplineMoveConfig,
				EnableSplineMoveSync = true,
				EnableMovementSync = false,
				NeedMoveToStartPoint = false,
				SplineMoveRuntimeData = sceneItemSplineMoveRuntimeData
			});
		}
		else if (curSplineMoveTask.SplineEntityId != protoSplineId || !curSplineMoveTask.CheckSplineMoveConfigEqual(sceneItemSplineMoveConfig))
		{
			Log instance4 = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer4 = default;
			buffer4[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer4[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
			buffer4[2] = ("SplineEntityId", protoSplineId);
			buffer4[3] = ("SplineMoveRuntimeData", sceneItemSplineMoveRuntimeData);
			buffer4[4] = ("SplineMoveConfig", sceneItemSplineMoveConfig);
			instance4.Info((ELogModule)76, (ELogAuthor)40, "[SceneItemMoveComponent.OnRecvSyncSplineMoving] 当前样条ID或移动task参数与同步信息不同，中断并开始新的样条移动task", (ReadOnlySpan<(string, object)>)buffer4);
			curSplineMoveTask.EndTask(success: false);
			StartSplineMoveTask(new SceneItemSplineMoveTaskParam
			{
				SplineId = protoSplineId,
				SplineMoveConfig = sceneItemSplineMoveConfig,
				EnableSplineMoveSync = true,
				EnableMovementSync = false,
				NeedMoveToStartPoint = false,
				SplineMoveRuntimeData = sceneItemSplineMoveRuntimeData
			});
		}
		else if (!IsSplineMoving())
		{
			Log instance5 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer5 = default;
			buffer5[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer5[1] = ("SplineEntityId", protoSplineId);
			buffer5[2] = ("SplineMoveRuntimeData", sceneItemSplineMoveRuntimeData);
			buffer5[3] = ("SplineMoveConfig", sceneItemSplineMoveConfig);
			instance5.Info((ELogModule)76, (ELogAuthor)40, "[SceneItemMoveComponent.OnRecvSyncSplineMoving] 当前样条移动task未在进行样条移动，中断并开始新的样条移动task", (ReadOnlySpan<(string, object)>)buffer5);
			curSplineMoveTask.EndTask(success: false);
			StartSplineMoveTask(new SceneItemSplineMoveTaskParam
			{
				SplineId = protoSplineId,
				SplineMoveConfig = sceneItemSplineMoveConfig,
				EnableSplineMoveSync = true,
				EnableMovementSync = false,
				NeedMoveToStartPoint = false,
				SplineMoveRuntimeData = sceneItemSplineMoveRuntimeData
			});
		}
		else
		{
			bool flag = false;
			flag = UpdateSplineMoveDistanceByRuntimeData(sceneItemSplineMoveRuntimeData) | flag;
			if (UpdateSplineMoveRotationByRuntimeData(sceneItemSplineMoveRuntimeData) | flag)
			{
				UeTickComponent?.TickMovement(0f, bForceTick: true);
			}
		}
	}

	public void OnRecvSyncSplineStop(int protoSplineId, MoveSplineConfig? protoMoveSplineConfig = null, SceneItemSplineRuntimeData? protoRuntimeData = null)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
		buffer[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
		buffer[2] = ("SplineEntityId", protoSplineId);
		instance.Info((ELogModule)76, (ELogAuthor)40, "[SceneItemMoveComponent.OnRecvSyncSplineStop] 停止样条移动task", (ReadOnlySpan<(string, object)>)buffer);
		ISceneItemSplineMoveConfig sceneItemSplineMoveConfig = SceneItemSplineMoveTaskUtils.CreateDefaultGeneralConfig();
		if (!SceneItemSplineMoveTaskUtils.ParseProtoSplineMoveConfigToGeneralConfig(protoSplineId, protoMoveSplineConfig, sceneItemSplineMoveConfig))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer2[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
			buffer2[2] = ("SplineEntityId", protoSplineId);
			instance2.Error((ELogModule)76, (ELogAuthor)40, "[SceneItemMoveComponent.OnRecvSyncSplineStop] 解析样条移动协议中的样条移动配置失败", (ReadOnlySpan<(string, object)>)buffer2);
			return;
		}
		SceneItemSplineMoveRuntimeData sceneItemSplineMoveRuntimeData = SceneItemSplineMoveTaskUtils.CreateDefaultGeneralRuntimeData();
		if (!SceneItemSplineMoveTaskUtils.ParseProtoSplineMoveRuntimeDataToGeneralRuntimeData(protoRuntimeData, sceneItemSplineMoveRuntimeData))
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			buffer3[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer3[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
			buffer3[2] = ("SplineEntityId", protoSplineId);
			instance3.Error((ELogModule)76, (ELogAuthor)40, "[SceneItemMoveComponent.OnRecvSyncSplineStop] 解析样条移动协议中的样条移动运行时数据失败", (ReadOnlySpan<(string, object)>)buffer3);
			return;
		}
		SceneItemSplineMoveTask curSplineMoveTask = GetCurSplineMoveTask();
		if (curSplineMoveTask == null)
		{
			Log instance4 = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer4 = default;
			buffer4[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer4[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
			buffer4[2] = ("SplineEntityId", protoSplineId);
			buffer4[3] = ("SplineMoveRuntimeData", sceneItemSplineMoveRuntimeData);
			buffer4[4] = ("SplineMoveConfig", sceneItemSplineMoveConfig);
			instance4.Info((ELogModule)76, (ELogAuthor)40, "[SceneItemMoveComponent.OnRecvSyncSplineStop] 当前没有样条移动task，不需要处理停止", (ReadOnlySpan<(string, object)>)buffer4);
			return;
		}
		if (curSplineMoveTask.SplineEntityId != protoSplineId || !curSplineMoveTask.CheckSplineMoveConfigEqual(sceneItemSplineMoveConfig))
		{
			Log instance5 = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer5 = default;
			buffer5[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer5[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
			buffer5[2] = ("SplineEntityId", protoSplineId);
			buffer5[3] = ("SplineMoveRuntimeData", sceneItemSplineMoveRuntimeData);
			buffer5[4] = ("SplineMoveConfig", sceneItemSplineMoveConfig);
			instance5.Error((ELogModule)76, (ELogAuthor)40, "[SceneItemMoveComponent.OnRecvSyncSplineStop] 当前样条ID或移动task参数与同步信息不同，不处理停止", (ReadOnlySpan<(string, object)>)buffer5);
			return;
		}
		if (MoveComponent != null && IsSplineMoving())
		{
			bool flag = false;
			flag = UpdateSplineMoveDistanceByRuntimeData(sceneItemSplineMoveRuntimeData, 0f) | flag;
			if (UpdateSplineMoveRotationByRuntimeData(sceneItemSplineMoveRuntimeData, 0f) | flag)
			{
				UeTickComponent?.TickMovement(0f, bForceTick: true);
			}
		}
		curSplineMoveTask.EndTask(success: true);
	}

	public void OnRecvSyncSplineInterrupt(int protoSplineId, MoveSplineConfig? protoMoveSplineConfig = null, SceneItemSplineRuntimeData? protoRuntimeData = null)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
		buffer[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
		buffer[2] = ("SplineEntityId", protoSplineId);
		instance.Info((ELogModule)76, (ELogAuthor)40, "[SceneItemMoveComponent.OnRecvSyncSplineInterrupt] 中断样条移动task", (ReadOnlySpan<(string, object)>)buffer);
		ISceneItemSplineMoveConfig sceneItemSplineMoveConfig = SceneItemSplineMoveTaskUtils.CreateDefaultGeneralConfig();
		if (!SceneItemSplineMoveTaskUtils.ParseProtoSplineMoveConfigToGeneralConfig(protoSplineId, protoMoveSplineConfig, sceneItemSplineMoveConfig))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer2[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
			buffer2[2] = ("SplineEntityId", protoSplineId);
			instance2.Error((ELogModule)76, (ELogAuthor)40, "[SceneItemMoveComponent.OnRecvSyncSplineInterrupt] 解析样条移动协议中的样条移动配置失败", (ReadOnlySpan<(string, object)>)buffer2);
			return;
		}
		SceneItemSplineMoveRuntimeData sceneItemSplineMoveRuntimeData = SceneItemSplineMoveTaskUtils.CreateDefaultGeneralRuntimeData();
		if (!SceneItemSplineMoveTaskUtils.ParseProtoSplineMoveRuntimeDataToGeneralRuntimeData(protoRuntimeData, sceneItemSplineMoveRuntimeData))
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			buffer3[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer3[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
			buffer3[2] = ("SplineEntityId", protoSplineId);
			instance3.Error((ELogModule)76, (ELogAuthor)40, "[SceneItemMoveComponent.OnRecvSyncSplineInterrupt] 解析样条移动协议中的样条移动运行时数据失败", (ReadOnlySpan<(string, object)>)buffer3);
			return;
		}
		SceneItemSplineMoveTask curSplineMoveTask = GetCurSplineMoveTask();
		if (curSplineMoveTask == null)
		{
			Log instance4 = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer4 = default;
			buffer4[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer4[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
			buffer4[2] = ("SplineEntityId", protoSplineId);
			buffer4[3] = ("SplineMoveRuntimeData", sceneItemSplineMoveRuntimeData);
			buffer4[4] = ("SplineMoveConfig", sceneItemSplineMoveConfig);
			instance4.Info((ELogModule)76, (ELogAuthor)40, "[SceneItemMoveComponent.OnRecvSyncSplineInterrupt] 当前没有样条移动task，不需要处理中断", (ReadOnlySpan<(string, object)>)buffer4);
			return;
		}
		if (curSplineMoveTask.SplineEntityId != protoSplineId || !curSplineMoveTask.CheckSplineMoveConfigEqual(sceneItemSplineMoveConfig))
		{
			Log instance5 = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer5 = default;
			buffer5[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer5[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
			buffer5[2] = ("SplineEntityId", protoSplineId);
			buffer5[3] = ("SplineMoveRuntimeData", sceneItemSplineMoveRuntimeData);
			buffer5[4] = ("SplineMoveConfig", sceneItemSplineMoveConfig);
			instance5.Error((ELogModule)76, (ELogAuthor)40, "[SceneItemMoveComponent.OnRecvSyncSplineInterrupt] 当前样条ID或移动task参数与同步信息不同，不处理中断", (ReadOnlySpan<(string, object)>)buffer5);
			return;
		}
		if (MoveComponent != null && IsSplineMoving())
		{
			bool flag = false;
			flag = UpdateSplineMoveDistanceByRuntimeData(sceneItemSplineMoveRuntimeData, 0f) | flag;
			if (UpdateSplineMoveRotationByRuntimeData(sceneItemSplineMoveRuntimeData, 0f) | flag)
			{
				UeTickComponent?.TickMovement(0f, bForceTick: true);
			}
		}
		curSplineMoveTask?.EndTask(success: false);
	}

	public void OnRecvSyncSplineSwitch(int protoSplineId, MoveSplineConfig? protoMoveSplineConfig = null, SceneItemSplineRuntimeData? protoRuntimeData = null)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
		buffer[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
		buffer[2] = ("NewSplineEntityId", protoSplineId);
		instance.Info((ELogModule)76, (ELogAuthor)40, "[SceneItemMoveComponent.OnRecvSyncSplineSwitch] 接收切换样条移动", (ReadOnlySpan<(string, object)>)buffer);
		ISceneItemSplineMoveConfig sceneItemSplineMoveConfig = SceneItemSplineMoveTaskUtils.CreateDefaultGeneralConfig();
		if (!SceneItemSplineMoveTaskUtils.ParseProtoSplineMoveConfigToGeneralConfig(protoSplineId, protoMoveSplineConfig, sceneItemSplineMoveConfig))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer2[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
			buffer2[2] = ("NewSplineEntityId", protoSplineId);
			instance2.Error((ELogModule)76, (ELogAuthor)40, "[SceneItemMoveComponent.OnRecvSyncSplineSwitch] 解析样条移动协议中的新样条配置失败", (ReadOnlySpan<(string, object)>)buffer2);
			return;
		}
		SceneItemSplineMoveRuntimeData sceneItemSplineMoveRuntimeData = SceneItemSplineMoveTaskUtils.CreateDefaultGeneralRuntimeData();
		if (!SceneItemSplineMoveTaskUtils.ParseProtoSplineMoveRuntimeDataToGeneralRuntimeData(protoRuntimeData, sceneItemSplineMoveRuntimeData))
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			buffer3[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer3[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
			buffer3[2] = ("NewSplineEntityId", protoSplineId);
			instance3.Error((ELogModule)76, (ELogAuthor)40, "[SceneItemMoveComponent.OnRecvSyncSplineSwitch] 解析样条移动协议中的运行时数据失败", (ReadOnlySpan<(string, object)>)buffer3);
		}
		else
		{
			SwitchSplineMoveTask(new SceneItemSplineMoveTaskParam
			{
				SplineId = protoSplineId,
				SplineMoveConfig = sceneItemSplineMoveConfig,
				EnableSplineMoveSync = true,
				EnableMovementSync = false,
				NeedMoveToStartPoint = false,
				SplineMoveRuntimeData = sceneItemSplineMoveRuntimeData
			});
		}
	}

	public void StopMove(bool broadcastStopCallback = true, bool boardcastIndexCallback = true)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Invalid comparison between Unknown and I4
		if (Info.Instance.EnableForceTick)
		{
			MoveTargetList.Clear();
			CurState = ERunningState.STOP;
			return;
		}
		if (!IsMovingPrepareCompleted)
		{
			MoveTargetList.Clear();
			return;
		}
		UKuroSceneItemMoveComponent? moveComponent = MoveComponent;
		int num;
		int num2;
		if (moveComponent == null)
		{
			num = 0;
		}
		else
		{
			num = (moveComponent.IsMoving(true) ? 1 : 0);
			if (num != 0)
			{
				UKuroSceneItemMoveComponent? moveComponent2 = MoveComponent;
				num2 = ((moveComponent2 == null || (int)moveComponent2.GetSplineRunState() > 0) ? 1 : 0);
				goto IL_0061;
			}
		}
		num2 = 0;
		goto IL_0061;
		IL_0061:
		bool flag = (byte)num2 != 0;
		if (num != 0)
		{
			if (!flag)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
				buffer[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
				instance.Info((ELogModule)76, (ELogAuthor)40, "SceneItemMoveComponent 非样条移动中断", (ReadOnlySpan<(string, object)>)buffer);
				EventSystem.Instance.EmitWithTarget<Entity>(((EntityComponent)this).Entity, EEventName.OnSceneItemMoveBroken, ((EntityComponent)this).Entity);
			}
			else
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
				buffer2[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
				instance2.Info((ELogModule)76, (ELogAuthor)40, "SceneItemMoveComponent 样条移动中断", (ReadOnlySpan<(string, object)>)buffer2);
				EventSystem.Instance.EmitWithTarget<Entity>(((EntityComponent)this).Entity, EEventName.OnSceneItemMoveBroken, ((EntityComponent)this).Entity);
				EventSystem.Instance.EmitWithTarget<Entity>(((EntityComponent)this).Entity, EEventName.OnSceneItemSplineMoveBroken, ((EntityComponent)this).Entity);
			}
		}
		MoveComponent.StopAllMove(broadcastStopCallback, boardcastIndexCallback);
	}

	private void AddUeArrivePointCallback(Action<int> callback)
	{
		MoveComponent.OnArrivePointCallback.Add(callback);
	}

	private void RemoveUeArrivePointCallback(Action<int> callback)
	{
		MoveComponent.OnArrivePointCallback.Remove(callback);
	}

	private void OnUeArrivePointCallback(int index)
	{
		CallOnArrivePointCallbacks(index);
	}

	public void AddOnArrivePointCallback(Action<int> callback)
	{
		if (!OnArrivePointCallbacks.Contains(callback))
		{
			OnArrivePointCallbacks.Add(callback);
		}
	}

	public void RemoveOnArrivePointCallback(Action<int> callback)
	{
		int num = OnArrivePointCallbacks.IndexOf(callback);
		if (num != -1)
		{
			OnArrivePointCallbacks.RemoveAt(num);
		}
	}

	public void ClearOnArrivePointCallbacks()
	{
		OnArrivePointCallbacks.Clear();
	}

	private void CallOnArrivePointCallbacks(int index)
	{
		foreach (Action<int> item in new List<Action<int>>(OnArrivePointCallbacks))
		{
			item(index);
		}
	}

	private void AddUeMoveStopCallback(Action callback)
	{
		MoveComponent.OnMoveStopCallback.Add(callback);
	}

	private void RemoveUeMoveStopCallback(Action callback)
	{
		MoveComponent.OnMoveStopCallback.Remove(callback);
	}

	private void OnUeMoveStopCallback()
	{
		EMoveMode moveMode = MoveMode;
		MoveMode = EMoveMode.None;
		TagComp?.RemoveTag(GameplayTagDefine.EGameplayTagId["关卡.移动机关.样条移动.移动中"]);
		switch (moveMode)
		{
		case EMoveMode.Simple:
			OnUeMoveStopCallbackForSimpleMove();
			break;
		case EMoveMode.Spline:
			OnUeMoveStopCallbackForSplineMove();
			break;
		case EMoveMode.Track:
			OnUeMoveStopCallbackForTrackMove();
			break;
		}
	}

	private void OnUeMoveStopCallbackForSimpleMove()
	{
		ActorComp?.ResetAllCachedTime();
		CallOnMoveStopCallbacksWithEntity();
		CallOnMoveStopCallbacks();
		EventSystem.Instance.EmitWithTarget<Entity>(((EntityComponent)this).Entity, EEventName.OnSceneItemMoveStopped, ((EntityComponent)this).Entity);
	}

	private void OnUeMoveStopCallbackForSplineMove()
	{
		Log.Instance.Info((ELogModule)76, (ELogAuthor)40, "SceneItemMoveComponent 样条移动停止", new ReadOnlySpan<(string, object)>(("EntityId", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
		ActorComp?.ResetAllCachedTime();
		InPotral = false;
		CallOnMoveStopCallbacksWithEntity();
		CallOnMoveStopCallbacks();
		EventSystem.Instance.EmitWithTarget<Entity>(((EntityComponent)this).Entity, EEventName.OnSceneItemMoveStopped, ((EntityComponent)this).Entity);
		EventSystem.Instance.EmitWithTarget<Entity>(((EntityComponent)this).Entity, EEventName.OnSceneItemSplineMoveStopped, ((EntityComponent)this).Entity);
	}

	private void OnUeMoveStopCallbackForTrackMove()
	{
		ActorComp?.ResetAllCachedTime();
		ResetTrackMode();
		CallOnMoveStopCallbacksWithEntity();
		CallOnMoveStopCallbacks();
		EventSystem.Instance.EmitWithTarget<Entity>(((EntityComponent)this).Entity, EEventName.OnSceneItemMoveStopped, ((EntityComponent)this).Entity);
	}

	public void AddStopMoveCallback(Action callback)
	{
		if (!MoveStopCallbacks.Contains(callback))
		{
			MoveStopCallbacks.Add(callback);
		}
	}

	public void RemoveStopMoveCallback(Action callback)
	{
		int num = MoveStopCallbacks.IndexOf(callback);
		if (num != -1)
		{
			MoveStopCallbacks.RemoveAt(num);
		}
	}

	public void ClearStopMoveCallback()
	{
		MoveStopCallbacks.Clear();
	}

	private void CallOnMoveStopCallbacks()
	{
		foreach (Action item in new List<Action>(MoveStopCallbacks))
		{
			item();
		}
	}

	public void AddStopMoveCallbackWithEntity(Action<Entity> callback)
	{
		if (!MoveStopCallbacksWithEntity.Contains(callback))
		{
			MoveStopCallbacksWithEntity.Add(callback);
		}
	}

	public void RemoveStopMoveCallbackWithEntity(Action<Entity> callback)
	{
		int num = MoveStopCallbacksWithEntity.IndexOf(callback);
		if (num != -1)
		{
			MoveStopCallbacksWithEntity.RemoveAt(num);
		}
	}

	public void ClearStopMoveCallbacksWithEntity()
	{
		MoveStopCallbacksWithEntity.Clear();
	}

	private void CallOnMoveStopCallbacksWithEntity()
	{
		foreach (Action<Entity> item in new List<Action<Entity>>(MoveStopCallbacksWithEntity))
		{
			item(((EntityComponent)this).Entity);
		}
	}

	public string GetDebugString()
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		string text = "";
		UKuroSceneItemMoveComponent? moveComponent = MoveComponent;
		if (moveComponent == null || !((UnrealObject)moveComponent).IsValid())
		{
			return text;
		}
		bool flag = MoveComponent.IsMoving(true);
		text += $"移动中: {flag}\n";
		if (!flag)
		{
			return text;
		}
		ESimpleRunState simpleRunState = MoveComponent.GetSimpleRunState();
		text += $"简单移动状态: {simpleRunState}\n";
		ESplineRunState splineRunState = MoveComponent.GetSplineRunState();
		text += $"样条移动状态: {splineRunState}\n";
		if ((int)splineRunState != 0)
		{
			FSplineMoveDynamicSpeedData dynamicSpeedData = MoveComponent.SplineMoveData.DynamicSpeedData;
			text += "动态速度参数:\n";
			text += $"\tCurrentSpeed: {dynamicSpeedData.CurrentSpeed:F2}\n";
			text += $"\tTargetSpeed: {dynamicSpeedData.TargetSpeed:F2}\n";
			text += $"\tAcceleration: {dynamicSpeedData.Acceleration:F2}\n";
			text += $"\tEndDis: {dynamicSpeedData.EndDis:F2}\n";
			FSplineMoveStaticTimeDisData staticTimeDisData = MoveComponent.SplineMoveData.StaticTimeDisData;
			text += "固定时间参数:\n";
			string text2 = text;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 1);
			defaultInterpolatedStringHandler.AppendLiteral("\tTimeDisCurveValid: ");
			UCurveFloat timeDisCurve = staticTimeDisData.TimeDisCurve;
			defaultInterpolatedStringHandler.AppendFormatted(timeDisCurve != null && ((UnrealObject)timeDisCurve).IsValid());
			defaultInterpolatedStringHandler.AppendLiteral("\n");
			text = text2 + defaultInterpolatedStringHandler.ToStringAndClear();
		}
		return text;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SceneItemMoveComponent sceneItemMoveComponent = (SceneItemMoveComponent)(object)componentTemplate;
		if (sceneItemMoveComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (sceneItemMoveComponent.MoveComponent == null)
		{
			MoveComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComponent), "MoveComponent"))
		{
			return false;
		}
		if (sceneItemMoveComponent.SyncComp == null)
		{
			SyncComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SyncComp), "SyncComp"))
		{
			return false;
		}
		if (sceneItemMoveComponent.PropertyComp == null)
		{
			PropertyComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PropertyComp), "PropertyComp"))
		{
			return false;
		}
		if (sceneItemMoveComponent.CreatureDataComp == null)
		{
			CreatureDataComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComp), "CreatureDataComp"))
		{
			return false;
		}
		if (sceneItemMoveComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		if (sceneItemMoveComponent.UeTickComponent == null)
		{
			UeTickComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)UeTickComponent), "UeTickComponent"))
		{
			return false;
		}
		MoveMode = sceneItemMoveComponent.MoveMode;
		TrackMode = sceneItemMoveComponent.TrackMode;
		IsSyncing = sceneItemMoveComponent.IsSyncing;
		ForceSyncingInternal = sceneItemMoveComponent.ForceSyncingInternal;
		if (sceneItemMoveComponent.Velocity == null)
		{
			Velocity = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Velocity), "Velocity"))
		{
			return false;
		}
		if (sceneItemMoveComponent.MoveTargetList == null)
		{
			MoveTargetList = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveTargetList), "MoveTargetList"))
		{
			return false;
		}
		CurState = sceneItemMoveComponent.CurState;
		if (sceneItemMoveComponent.StartLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StartLocation), "StartLocation"))
		{
			return false;
		}
		if (sceneItemMoveComponent.TargetLocation == null)
		{
			TargetLocation = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TargetLocation), "TargetLocation"))
		{
			return false;
		}
		if (sceneItemMoveComponent.CurLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurLocation), "CurLocation"))
		{
			return false;
		}
		MaxDist = sceneItemMoveComponent.MaxDist;
		InPotral = sceneItemMoveComponent.InPotral;
		IsMovingPrepareCompletedInternal = sceneItemMoveComponent.IsMovingPrepareCompletedInternal;
		NeedTickOutside = sceneItemMoveComponent.NeedTickOutside;
		if (sceneItemMoveComponent.OnArrivePointCallbacks != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnArrivePointCallbacks), "OnArrivePointCallbacks"))
		{
			return false;
		}
		if (sceneItemMoveComponent.MoveStopCallbacks != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveStopCallbacks), "MoveStopCallbacks"))
		{
			return false;
		}
		if (sceneItemMoveComponent.MoveStopCallbacksWithEntity != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveStopCallbacksWithEntity), "MoveStopCallbacksWithEntity"))
		{
			return false;
		}
		return true;
	}
}
