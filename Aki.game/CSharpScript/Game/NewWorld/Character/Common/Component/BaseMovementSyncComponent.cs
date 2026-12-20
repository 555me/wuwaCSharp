using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.CombatMessage;
using CSharpScript.Game.Utils;
using CSharpScript.Typing;
using Google.Protobuf;
using Google.Protobuf.Collections;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component;

public class BaseMovementSyncComponent : EntityComponent, IMoveSync
{
	private static readonly int IsWithEditor = (KuroApplication.IsWithEditor() ? 1 : 0);

	protected BaseActorComponent? ActorComp;

	protected CharacterTimeScaleComponent? TimeScaleComp;

	protected BaseMoveComponent? MoveComp;

	protected CreatureDataComponent? CreatureDataComp;

	protected bool EnableMovementSyncInternal;

	protected EntityHandle? CacheBaseEntityHandle;

	protected readonly Vector CacheRelativeLocation = Vector.Create();

	protected readonly Rotator CacheRelativeRotator = Rotator.Create();

	protected readonly Vector CacheFinalLocation = Vector.Create();

	protected readonly Rotator CacheFinalRotator = Rotator.Create();

	protected readonly Vector CacheVelocity = Vector.Create();

	public int ControllerPlayerId;

	private readonly float MaxExtraOffset = 1f;

	protected readonly Vector TmpVector = Vector.Create();

	protected readonly Vector TmpVector2 = Vector.Create();

	protected bool LastHasBaseMovement;

	protected BasePlatform? LastBasePlatform;

	public bool LastMoveAutonomousProxy;

	protected bool LastRelativeMove;

	protected bool LastMove;

	protected double LastSendTime;

	protected int LastReceiveControllerPlayerId;

	protected readonly Vector LastSendLocation = Vector.Create();

	protected readonly Rotator LastSendRotation = Rotator.Create();

	protected readonly Vector LastLocation = Vector.Create();

	protected readonly Rotator LastRotation = Rotator.Create();

	protected bool IsPending;

	protected double PendingTime;

	public static readonly float PendingMoveCacheTime = 0.08f;

	public static readonly float MaxPendingMoveCacheTime = 1f;

	public float SingleModeSendInterval = 1f;

	public static readonly float SingleModeSendLocationTolerance = 10f;

	public static readonly float SingleModeSendRotationTolerance = 5f;

	public static readonly float SingleModeSendLocationToleranceMax = 600f;

	protected ReplaySample? LastReceiveMoveSample;

	protected ReplaySample? LastApplyMoveSample;

	protected MoveReplaySample? LastMoveSample;

	protected bool LastApplyMoveSampleUsed;

	protected double NowLogicTickTime;

	protected double LastLogicTickTime;

	protected double LastApplyLogicTickTime;

	private bool Activated;

	private float PkgLastTimeScale;

	private readonly Deque<ReplaySample> ReplaySampleQueue = new Deque<ReplaySample>(4);

	public Vector TmpLocation = Vector.Create();

	public Vector TmpLocation2 = Vector.Create();

	public Rotator TmpRotation = Rotator.Create();

	protected bool EnableMovementSync
	{
		get
		{
			return EnableMovementSyncInternal;
		}
		set
		{
			if (EnableMovementSyncInternal == value)
			{
				return;
			}
			EnableMovementSyncInternal = value;
			if (Activated)
			{
				if (value)
				{
					RecordLastData();
					ClearPendingMoveInfos();
					CollectSampleAndSend();
					CombatMessageController.Instance.RegisterPreTick((EntityComponent)(object)this, CustomPreTick);
					CombatMessageController.Instance.RegisterAfterTick((EntityComponent)(object)this, CustomAfterTick);
				}
				else
				{
					ClearReplaySamples();
					ClearPendingMoveInfos();
					CombatMessageController.Instance.UnregisterPreTick((EntityComponent)(object)this);
					CombatMessageController.Instance.UnregisterAfterTick((EntityComponent)(object)this);
				}
			}
		}
	}

	public List<MoveReplaySample> PendingMoveInfos { get; set; } = new List<MoveReplaySample>();

	public override bool NeedInitInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected virtual bool DefaultEnableMovementSync()
	{
		return false;
	}

	protected override bool OnInit()
	{
		EnableMovementSync = DefaultEnableMovementSync();
		return true;
	}

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>();
		TimeScaleComp = ((EntityComponent)this).Entity.GetComponent<CharacterTimeScaleComponent>();
		MoveComp = ((EntityComponent)this).Entity.GetComponent<BaseMoveComponent>();
		CreatureDataComp = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		if (!CombatMessageModel.Instance.AddMoveSync(this))
		{
			CombatLog.Instance.Warn(CombatLog.EDebugModule.Move, ((EntityComponent)this).Entity, "重复添加移动同步", default(ReadOnlySpan<(string, object)>));
		}
		return true;
	}

	protected override bool OnEnd()
	{
		if (!CombatMessageModel.Instance.DeleteMoveSync(this))
		{
			CombatLog.Instance.Warn(CombatLog.EDebugModule.Move, ((EntityComponent)this).Entity, "移除移动同步失败", default(ReadOnlySpan<(string, object)>));
		}
		EnableMovementSync = false;
		return true;
	}

	protected virtual void ApplyInput(int input, Rotator rotation)
	{
	}

	protected override void OnActivate()
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (LastReceiveMoveSample != null && Time.Instance.NowSeconds >= LastReceiveMoveSample.TimeStamp)
		{
			ActorComp.SetActorLocationAndRotation(LastReceiveMoveSample.Location.ToUeVector(false), LastReceiveMoveSample.Rotation.ToUeRotator(), "角色移动同步.处理出生位置刷新");
			LastLocation.DeepCopy(LastReceiveMoveSample.Location);
			LastRotation.DeepCopy(LastReceiveMoveSample.Rotation);
		}
		else
		{
			Vector lastLocation = LastLocation;
			FVectorDouble val = ActorComp.Owner.D_K2_GetActorLocation();
			lastLocation.DeepCopy(ref val);
			Rotator lastRotation = LastRotation;
			FRotator val2 = ActorComp.Owner.K2_GetActorRotation();
			lastRotation.DeepCopy(ref val2);
		}
		if (ActorComp.IsMoveAutonomousProxy)
		{
			CollectSampleAndSend();
		}
		LastMoveAutonomousProxy = ActorComp.IsMoveAutonomousProxy;
		if (EnableMovementSyncInternal)
		{
			CombatMessageController.Instance.RegisterPreTick((EntityComponent)(object)this, CustomPreTick);
			CombatMessageController.Instance.RegisterAfterTick((EntityComponent)(object)this, CustomAfterTick);
		}
		Activated = true;
	}

	public virtual MoveReplaySample GetCurrentMoveSample()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected Obj, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected Obj, but got Unknown
		MoveReplaySample val = MoveReplaySample.Create();
		val.Location = new Vector
		{
			X = (float)ActorComp.ActorLocationProxy.X,
			Y = (float)ActorComp.ActorLocationProxy.Y,
			Z = (float)ActorComp.ActorLocationProxy.Z
		};
		val.Rotation = new Rotator
		{
			Pitch = ActorComp.ActorRotationProxy.Pitch,
			Roll = ActorComp.ActorRotationProxy.Roll,
			Yaw = ActorComp.ActorRotationProxy.Yaw
		};
		val.ServerTimeStamp = (long)Time.Instance.CombatServerTime;
		val.TimeStamp = (float)Time.Instance.NowSeconds;
		if (((EntityComponent)this).Entity.GetTickInterval() > 1 && LastLogicTickTime > 0.0 && NowLogicTickTime > 0.0)
		{
			val.TickInterval = (int)((NowLogicTickTime - LastLogicTickTime) * 1000.0);
		}
		val.RTT = (int)Net.Instance.RttMs;
		val.TimeScale = ((EntityComponent)this).Entity.TimeDilation * (TimeScaleComp?.CurrentTimeScale ?? 1f);
		LastMoveSample = val;
		CompressData(val);
		return val;
	}

	protected void CompressData(MoveReplaySample data)
	{
		if (!GameModeModel.Instance.IsMulti)
		{
			data.LinearVelocity = null;
			data.MovementMode = 0;
			data.InputDirection = 0;
			data.RelativeMoveReplaySample = null;
			data.ControllerPitch = 0f;
			data.TimeScale = 0f;
			data.ServerTimeStamp = 0L;
			data.RTT = 0;
			data.SlideForward = null;
			data.TickInterval = 0;
		}
	}

	protected virtual void RecordLastData(bool isMove = false)
	{
		LastLocation.DeepCopy(ActorComp.ActorLocationProxy);
		LastRotation.DeepCopy(ActorComp.ActorRotationProxy);
		LastMoveAutonomousProxy = ActorComp.IsMoveAutonomousProxy;
		LastMove = isMove;
	}

	protected override void OnTick(float delta)
	{
		LastLogicTickTime = NowLogicTickTime;
		NowLogicTickTime = Time.Instance.NowSeconds;
	}

	private void CustomPreTick(float delta)
	{
		CustomPreTickInternal(delta);
	}

	protected virtual void CustomPreTickInternal(float delta)
	{
		if (!ActorComp.IsMoveAutonomousProxy && !((EntityComponent)this).Entity.GetComponent<BaseTagComponent>().HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.受击.被抓取"]))
		{
			IsPending = false;
			PendingMoveInfos.Clear();
			TickReplaySamples();
			if (LastMoveAutonomousProxy)
			{
				double num = Vector.Dist(LastLocation, ActorComp.ActorLocationProxy);
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("control", ActorComp.IsMoveAutonomousProxy);
				buffer[1] = ("diffDistance", num);
				instance.Warn((ELogModule)146, (ELogAuthor)14, "ChangeControl", (ReadOnlySpan<(string, object)>)buffer);
				ReportMoveDataDragDistance((float)num, toSelf: false);
			}
		}
	}

	protected virtual bool GetIsMoving()
	{
		if (LastLocation.Equals(ActorComp.ActorLocationProxy, 9.999999747378752E-05))
		{
			return !LastRotation.Equals(ActorComp.ActorRotationProxy, 0.0001f);
		}
		return true;
	}

	protected virtual bool GetImportantMove(bool moving)
	{
		if (!moving)
		{
			return LastMove;
		}
		return false;
	}

	protected virtual bool GetSecondaryImportantMove()
	{
		return false;
	}

	private void CustomAfterTick(float delta)
	{
		CustomAfterTickInternal(delta);
	}

	protected virtual void CustomAfterTickInternal(float delta)
	{
		if (!EnableMovementSync || !ActorComp.IsMoveAutonomousProxy)
		{
			RecordLastData();
		}
		else if (!(LastApplyLogicTickTime > 0.0) || LastApplyLogicTickTime != NowLogicTickTime)
		{
			LastApplyLogicTickTime = NowLogicTickTime;
			ControllerPlayerId = CreatureModel.Instance.GetPlayerId();
			ClearReplaySamples();
			bool isMoving = GetIsMoving();
			bool importantMove = GetImportantMove(isMoving);
			if (!GameModeModel.Instance.IsMulti)
			{
				TryPushMoveSingle(isMoving, ActorComp.ActorLocationProxy, ActorComp.ActorRotationProxy);
			}
			else
			{
				TryPushMoveMulti(isMoving, importantMove, ActorComp.ActorLocationProxy);
			}
			RecordLastData(isMoving);
		}
	}

	protected void TryPushMoveSingle(bool isMoving, Vector location, Rotator rotation)
	{
		bool flag = Time.Instance.NowSeconds - LastSendTime >= (double)SingleModeSendInterval;
		bool flag2 = !LastSendLocation.Equals(location, (double)SingleModeSendLocationTolerance) || !LastSendRotation.Equals(rotation, SingleModeSendRotationTolerance);
		bool flag3 = Global.BaseCharacter?.EntityId == ((ObjectBase)((EntityComponent)this).Entity).Id && !LastSendLocation.Equals(location, (double)SingleModeSendLocationToleranceMax);
		if (!isMoving && LastMove)
		{
			MoveReplaySample currentMoveSample = GetCurrentMoveSample();
			PendingMoveInfos.Add(currentMoveSample);
			CombatMessageModel.Instance.NeedPushMove = true;
		}
		else if ((isMoving & flag2) | flag3)
		{
			if (flag | flag3)
			{
				MoveReplaySample currentMoveSample2 = GetCurrentMoveSample();
				PendingMoveInfos.Add(currentMoveSample2);
				CombatMessageModel.Instance.NeedPushMove = true;
			}
			else if (GetSecondaryImportantMove())
			{
				MoveReplaySample currentMoveSample3 = GetCurrentMoveSample();
				PendingMoveInfos.Add(currentMoveSample3);
			}
		}
	}

	protected void TryPushMoveMulti(bool isMoving, bool importantMove, Vector location)
	{
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Invalid comparison between Unknown and I4
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		if (!LastMoveAutonomousProxy)
		{
			double num = Vector.Dist(LastLocation, location);
			ReportMoveDataDragDistance((float)num, toSelf: true);
			CombatLog instance = CombatLog.Instance;
			Entity entity = ((EntityComponent)this).Entity;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("上个控制者", ControllerPlayerId);
			buffer[1] = ("当前控制者", CreatureModel.Instance.GetPlayerId());
			buffer[2] = ("位移距离", num);
			instance.Info(CombatLog.EDebugModule.Move, entity, "移动来源切换自身", buffer);
		}
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		if (CombatDebugDrawController.Instance.DebugMonsterMovePath && (int)component.GetEntityType() == 2)
		{
			UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)GlobalData.World, LastLocation.ToUeVector(false), location.ToUeVector(false), new FLinearColor(0f, 1f, 0f, 1f), 15f, 0f);
		}
		if (CombatMessageModel.Instance.MoveSyncUdpMode)
		{
			if (importantMove)
			{
				CollectSampleAndSend(immediately: true);
			}
			else if (isMoving)
			{
				CollectSampleAndSendUdp();
			}
			return;
		}
		if (!IsPending)
		{
			if (!isMoving)
			{
				return;
			}
			IsPending = true;
			PendingTime = Time.Instance.NowSeconds;
			PendingMoveInfos.Clear();
		}
		MoveReplaySample currentMoveSample = GetCurrentMoveSample();
		new ReplaySample(currentMoveSample, CreatureModel.Instance.GetPlayerId(), Time.Instance.NowSeconds).TimeStamp = Time.Instance.NowSeconds;
		PendingMoveInfos.Add(currentMoveSample);
		if (Time.Instance.NowSeconds >= PendingTime + (double)PendingMoveCacheTime || !isMoving)
		{
			CombatMessageModel.Instance.NeedPushMove = true;
		}
	}

	protected void UpdateForcePushFlag(MovePackagePush movePkg)
	{
		if (!GameModeModel.Instance.IsMulti || !(EntityComponent)(object)ActorComp || !ActorComp.IsAutonomousProxy)
		{
			return;
		}
		foreach (MovingEntityData movingEntity in movePkg.MovingEntities)
		{
			foreach (MoveReplaySample moveInfo in movingEntity.MoveInfos)
			{
				if (PkgLastTimeScale != 1f && moveInfo.TimeScale == 1f)
				{
					movingEntity.ForcePush = true;
					PkgLastTimeScale = 1f;
					break;
				}
				PkgLastTimeScale = moveInfo.TimeScale;
			}
		}
	}

	public virtual void CollectSampleAndSend(bool immediately = false)
	{
		MoveReplaySample currentMoveSample = GetCurrentMoveSample();
		PendingMoveInfos.Add(currentMoveSample);
		if (immediately)
		{
			MovePackagePush val = MovePackagePush.Create();
			val.SceneOwnerId = (GameModeModel.Instance.IsMulti ? OnlineModel.Instance.OwnerId : CreatureModel.Instance.GetPlayerId());
			MovingEntityData val2 = CollectPendingMoveInfos();
			if (val2 != null)
			{
				val.MovingEntities.Add(val2);
				UpdateForcePushFlag(val);
			}
			Net.Instance.Send((EPushMessageId)26098, (IMessage)(object)val);
			LastSendTime = Time.Instance.NowSeconds;
		}
		else
		{
			CombatMessageModel.Instance.NeedPushMove = true;
		}
	}

	public void CollectSampleAndSendUdp()
	{
		if (Time.Instance.NowSeconds - LastSendTime < (double)CombatMessageModel.Instance.MoveSyncUdpSendInterval)
		{
			if (CombatMessageModel.Instance.MoveSyncUdpFullSampling)
			{
				MoveReplaySample currentMoveSample = GetCurrentMoveSample();
				PendingMoveInfos.Add(currentMoveSample);
			}
		}
		else
		{
			MoveReplaySample currentMoveSample2 = GetCurrentMoveSample();
			PendingMoveInfos.Add(currentMoveSample2);
			UDPMovePackagePush val = UDPMovePackagePush.Create();
			val.SceneOwnerId = (GameModeModel.Instance.IsMulti ? OnlineModel.Instance.OwnerId : CreatureModel.Instance.GetPlayerId());
			val.MovingEntities.Add(CollectPendingMoveInfos());
			Net.Instance.Send((EPushMessageId)16944, (IMessage)(object)val);
			LastSendTime = Time.Instance.NowSeconds;
		}
	}

	public MovingEntityData? CollectPendingMoveInfos()
	{
		int num = 0;
		foreach (MoveReplaySample pendingMoveInfo in PendingMoveInfos)
		{
			if (Time.Instance.NowSeconds < (double)(pendingMoveInfo.TimeStamp + MaxPendingMoveCacheTime))
			{
				break;
			}
			num++;
		}
		if (PendingMoveInfos.Count > 50)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("diff", Time.Instance.NowSeconds - (double)PendingMoveInfos[0].TimeStamp);
			buffer[1] = ("NowSeconds", Time.Instance.NowSeconds);
			buffer[2] = ("TimeStamp", PendingMoveInfos[0].TimeStamp);
			buffer[3] = ("length", PendingMoveInfos.Count);
			instance.Error((ELogModule)146, (ELogAuthor)14, "移动包过多", (ReadOnlySpan<(string, object)>)buffer);
		}
		if (num > 0)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("diff", Time.Instance.NowSeconds - (double)PendingMoveInfos[0].TimeStamp);
			buffer2[1] = ("NowSeconds", Time.Instance.NowSeconds);
			buffer2[2] = ("TimeStamp", PendingMoveInfos[0].TimeStamp);
			instance2.Warn((ELogModule)146, (ELogAuthor)14, "移动包过期", (ReadOnlySpan<(string, object)>)buffer2);
			while (num > 0)
			{
				PendingMoveInfos.RemoveAt(0);
				num--;
			}
		}
		if (PendingMoveInfos.Count == 0)
		{
			return null;
		}
		MovingEntityData val = MovingEntityData.Create();
		val.EntityId = ActorComp.CreatureData.GetCreatureDataId();
		val.Originator = CreatureModel.Instance.GetPlayerId();
		val.MoveInfos.AddRange((IEnumerable<MoveReplaySample>)PendingMoveInfos);
		List<MoveReplaySample> pendingMoveInfos = PendingMoveInfos;
		MoveReplaySample val2 = pendingMoveInfos[pendingMoveInfos.Count - 1];
		LastSendLocation.X = val2.Location.X;
		LastSendLocation.Y = val2.Location.Y;
		LastSendLocation.Z = val2.Location.Z;
		LastSendRotation.Roll = val2.Rotation.Roll;
		LastSendRotation.Pitch = val2.Rotation.Pitch;
		LastSendRotation.Yaw = val2.Rotation.Yaw;
		IsPending = false;
		LastSendTime = Time.Instance.NowSeconds;
		PendingMoveInfos = new List<MoveReplaySample>();
		return val;
	}

	public void ReceiveMoveInfos(RepeatedField<MoveReplaySample> moveInfos, int originator, float timestamp)
	{
		if (moveInfos.Count == 0)
		{
			CombatLog.Instance.Warn(CombatLog.EDebugModule.Move, ((EntityComponent)this).Entity, "收移动包失败，移动包长度为0", default(ReadOnlySpan<(string, object)>));
			return;
		}
		CombatMessageBuffer messageBufferByEntityId = CombatMessageModel.Instance.GetMessageBufferByEntityId(((ObjectBase)((EntityComponent)this).Entity).Id);
		if (messageBufferByEntityId == null)
		{
			CombatLog.Instance.Warn(CombatLog.EDebugModule.Move, ((EntityComponent)this).Entity, "收移动包失败，缓冲器查询失败", default(ReadOnlySpan<(string, object)>));
			return;
		}
		double num = (double)timestamp + messageBufferByEntityId.TimelineOffset;
		if (Time.Instance.NowSeconds > num)
		{
			double num2 = Time.Instance.NowSeconds - num;
			CombatLog instance = CombatLog.Instance;
			Entity entity = ((EntityComponent)this).Entity;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("missTime", num2);
			buffer[1] = ("TimeStamp", timestamp);
			instance.Warn(CombatLog.EDebugModule.Move, entity, "移动缓冲不足", buffer);
			ReportMoveDataBufferMissTime((float)(num2 * 1000.0));
		}
		if (LastReceiveControllerPlayerId != originator)
		{
			CombatLog instance2 = CombatLog.Instance;
			Entity entity2 = ((EntityComponent)this).Entity;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("上个控制者", LastReceiveControllerPlayerId);
			buffer2[1] = ("当前控制者", originator);
			buffer2[2] = ("TimeStamp", timestamp);
			instance2.Info(CombatLog.EDebugModule.Move, entity2, "移动协议包切换", buffer2);
		}
		foreach (MoveReplaySample moveInfo in moveInfos)
		{
			if (moveInfo.TimeStamp <= 0f)
			{
				Log.Instance.Error((ELogModule)146, (ELogAuthor)14, "[BaseMovementSyncComponent.ReceiveMoveInfos] TimeStamp不能小于等于0", new ReadOnlySpan<(string, object)>(("TimeStamp", (object)moveInfo.TimeStamp)));
			}
			float num3 = ((moveInfo.TickInterval > 0) ? ((float)moveInfo.TickInterval * 0.001f) : 0f);
			if (num3 > 0f)
			{
				num3 = MathUtils.Instance.Clamp(num3, 0f, MaxExtraOffset);
				CombatLog.Instance.Info(CombatLog.EDebugModule.Move, ((EntityComponent)this).Entity, "额外移动缓冲", ("extraOffset", (object)num3));
			}
			ReplaySample sample = new ReplaySample(moveInfo, originator, (double)moveInfo.TimeStamp + messageBufferByEntityId.TimelineOffset + (double)num3);
			AddReplaySample(sample);
		}
		LastReceiveControllerPlayerId = originator;
	}

	public bool GetEnableMovementSync()
	{
		return EnableMovementSync;
	}

	public void SetEnableMovementSync(bool enable, string reason = "")
	{
		CombatLog instance = CombatLog.Instance;
		Entity entity = ((EntityComponent)this).Entity;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("enable", enable);
		buffer[1] = ("reason", reason);
		instance.Info(CombatLog.EDebugModule.Move, entity, "SetEnableMovementSync", buffer);
		EnableMovementSync = enable;
	}

	public void AddReplaySample(ReplaySample sample)
	{
		while (!ReplaySampleQueue.Empty && ReplaySampleQueue.Rear.TimeStamp > sample.TimeStamp)
		{
			ReplaySampleQueue.RemoveRear();
		}
		ReplaySampleQueue.AddRear(sample);
		LastReceiveMoveSample = sample;
	}

	public void ClearReplaySamples()
	{
		ReplaySampleQueue.Clear();
		LastApplyMoveSample = null;
	}

	public void ClearPendingMoveInfos()
	{
		PendingMoveInfos.Clear();
		IsPending = false;
	}

	public void CloneMoveSampleInfos(BaseMovementSyncComponent otherMoveSyncComp)
	{
		ReplaySampleQueue.Clone(otherMoveSyncComp.ReplaySampleQueue);
	}

	protected virtual bool CalcRelativeMove(ReplaySample sample1, ReplaySample sample2, float lerpPercent, Vector outLocation, Rotator outRotator)
	{
		return false;
	}

	protected virtual EntityHandle? CheckRelativeMove(ReplaySample sample1, ReplaySample sample2, float lerpPercent, Vector outLocation, Rotator outRotator)
	{
		return null;
	}

	protected virtual bool TransformFromRelativeMove(EntityHandle handle, Vector location, Rotator rotator, Vector outLocation, Rotator outRotator)
	{
		return false;
	}

	public virtual void TickReplaySamples()
	{
		double nowSeconds = Time.Instance.NowSeconds;
		if (LastApplyMoveSample != null && nowSeconds - LastApplyMoveSample.TimeStamp > 1.0)
		{
			CombatLog.Instance.Info(CombatLog.EDebugModule.Move, ((EntityComponent)this).Entity, "不连贯的样条点丢弃", ("diff", (object)(nowSeconds - LastApplyMoveSample.TimeStamp)));
			LastApplyMoveSample = null;
		}
		while (!ReplaySampleQueue.Empty)
		{
			ReplaySample lastApplyMoveSample = LastApplyMoveSample;
			ReplaySample front = ReplaySampleQueue.Front;
			if (nowSeconds >= front.TimeStamp)
			{
				LastApplyMoveSample = front;
				LastApplyMoveSampleUsed = false;
				ReplaySampleQueue.RemoveFront();
				continue;
			}
			if (lastApplyMoveSample != null)
			{
				float num = (float)MathUtils.Instance.RangeClamp(nowSeconds, lastApplyMoveSample.TimeStamp, front.TimeStamp, 0.0, 1.0);
				CacheBaseEntityHandle = CheckRelativeMove(lastApplyMoveSample, front, num, CacheRelativeLocation, CacheRelativeRotator);
				if (CacheBaseEntityHandle != null && TransformFromRelativeMove(CacheBaseEntityHandle, CacheRelativeLocation, CacheRelativeRotator, CacheFinalLocation, CacheFinalRotator))
				{
					_ = LastRelativeMove;
					LastRelativeMove = true;
				}
				else
				{
					Vector.Lerp(lastApplyMoveSample.Location, front.Location, (double)num, CacheFinalLocation);
					Rotator.Lerp(lastApplyMoveSample.Rotation, front.Rotation, num, CacheFinalRotator);
					_ = LastRelativeMove;
					LastRelativeMove = false;
				}
				Vector.Lerp(lastApplyMoveSample.LinearVelocity, front.LinearVelocity, (double)num, CacheVelocity);
				float controllerPitch = MathUtils.Instance.Lerp(MathCommon.WrapAngle(lastApplyMoveSample.ControllerPitch), MathCommon.WrapAngle(front.ControllerPitch), num);
				ApplyMoveSample(lastApplyMoveSample.MovementMode, CacheFinalLocation, CacheFinalRotator, lastApplyMoveSample.LinearVelocity, lastApplyMoveSample.SlideForward, front.ControllerPlayerId, lastApplyMoveSample.Input, controllerPitch, lastApplyMoveSample.TimeScale, lastApplyMoveSample.ServerTimeStamp, lastApplyMoveSample.Rtt);
				LastApplyMoveSampleUsed = true;
			}
			break;
		}
		if (ReplaySampleQueue.Empty && !LastApplyMoveSampleUsed && LastApplyMoveSample != null)
		{
			ReplaySample lastApplyMoveSample2 = LastApplyMoveSample;
			CacheBaseEntityHandle = CheckRelativeMove(lastApplyMoveSample2, lastApplyMoveSample2, 1f, CacheRelativeLocation, CacheRelativeRotator);
			bool flag = CacheBaseEntityHandle != null && TransformFromRelativeMove(CacheBaseEntityHandle, CacheRelativeLocation, CacheRelativeRotator, CacheFinalLocation, CacheFinalRotator);
			ApplyMoveSample(LastApplyMoveSample.MovementMode, flag ? CacheFinalLocation : lastApplyMoveSample2.Location, flag ? CacheFinalRotator : lastApplyMoveSample2.Rotation, LastApplyMoveSample.LinearVelocity, LastApplyMoveSample.SlideForward, LastApplyMoveSample.ControllerPlayerId, LastApplyMoveSample.Input, LastApplyMoveSample.ControllerPitch, LastApplyMoveSample.TimeScale, LastApplyMoveSample.ServerTimeStamp, LastApplyMoveSample.Rtt);
			LastApplyMoveSampleUsed = true;
		}
	}

	protected virtual void ApplyMoveSample(int movementMode, Vector location, Rotator rotator, Vector linearVelocity, Vector slideForward, int controllerPlayerId, int input, float controllerPitch, float timeScale, long serverTimeStamp, float originRtt)
	{
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Invalid comparison between Unknown and I4
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		if (LastMoveAutonomousProxy || ControllerPlayerId != controllerPlayerId)
		{
			double num = Vector.Dist(LastLocation, CacheFinalLocation);
			CombatLog instance = CombatLog.Instance;
			Entity entity = ((EntityComponent)this).Entity;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("上个控制者", ControllerPlayerId);
			buffer[1] = ("当前控制者", controllerPlayerId);
			buffer[2] = ("位移距离", num.ToString("#"));
			instance.Info(CombatLog.EDebugModule.Move, entity, "移动来源切换", buffer);
		}
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		if (CombatDebugDrawController.Instance.DebugMonsterMovePath && (int)component.GetEntityType() == 2)
		{
			UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)GlobalData.World, LastLocation.ToUeVector(false), CacheFinalLocation.ToUeVector(false), new FLinearColor(1f, 0f, 0f, 1f), 15f, 0f);
		}
		ControllerPlayerId = controllerPlayerId;
		ActorComp.SetActorLocationAndRotation(location.ToUeVector(false), rotator.ToUeRotator(), "角色移动同步.添加简单位移");
		float bufferTime = 0f;
		if (LastReceiveMoveSample != null)
		{
			bufferTime = (float)((LastReceiveMoveSample.TimeStamp - Time.Instance.NowSeconds) * 1000.0);
		}
		ReportMoveDataApplyInfo((float)(Time.Instance.CombatServerTime - (double)serverTimeStamp), bufferTime, originRtt);
	}

	public string VectorToString(Vector? vector)
	{
		if (vector == null)
		{
			return "[-]";
		}
		return $"[{vector.X:#},{vector.Y:#},{vector.Z:#}]";
	}

	public string VectorToString(Vector? vector)
	{
		if (vector == null)
		{
			return "[-]";
		}
		return $"[{vector.X:#},{vector.Y:#},{vector.Z:#}]";
	}

	public string MoveInfosToString(IList<MoveReplaySample> moveInfos)
	{
		MoveReplaySample val = moveInfos[0];
		MoveReplaySample val2 = moveInfos[moveInfos.Count - 1];
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(49, 9);
		defaultInterpolatedStringHandler.AppendLiteral("length:");
		defaultInterpolatedStringHandler.AppendFormatted(moveInfos.Count);
		defaultInterpolatedStringHandler.AppendLiteral(", t:");
		defaultInterpolatedStringHandler.AppendFormatted(val.TimeStamp, "F3");
		defaultInterpolatedStringHandler.AppendLiteral("-");
		defaultInterpolatedStringHandler.AppendFormatted(val2.TimeStamp, "F3");
		defaultInterpolatedStringHandler.AppendLiteral(", position:");
		defaultInterpolatedStringHandler.AppendFormatted(VectorToString(val.Location));
		defaultInterpolatedStringHandler.AppendLiteral("-");
		defaultInterpolatedStringHandler.AppendFormatted(VectorToString(val2.Location));
		defaultInterpolatedStringHandler.AppendLiteral(", refPos:");
		RelativeMoveReplaySample relativeMoveReplaySample = val2.RelativeMoveReplaySample;
		defaultInterpolatedStringHandler.AppendFormatted(VectorToString((relativeMoveReplaySample != null) ? relativeMoveReplaySample.RelativeLocation : null));
		defaultInterpolatedStringHandler.AppendLiteral(" r:");
		Rotator rotation = val.Rotation;
		defaultInterpolatedStringHandler.AppendFormatted((rotation != null) ? new float?(rotation.Yaw) : ((float?)null), "#");
		defaultInterpolatedStringHandler.AppendLiteral("-");
		Rotator rotation2 = val2.Rotation;
		defaultInterpolatedStringHandler.AppendFormatted((rotation2 != null) ? new float?(rotation2.Yaw) : ((float?)null), "#");
		defaultInterpolatedStringHandler.AppendLiteral(", timeScale:");
		defaultInterpolatedStringHandler.AppendFormatted(val2.TimeScale);
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	public string MoveInfoToString(MoveReplaySample moveInfo)
	{
		return $"t:{moveInfo.TimeStamp:F3}, position:{VectorToString(moveInfo.Location)}, timeScale:{moveInfo.TimeScale}";
	}

	public string MoveInfoToString(ReplaySample moveInfo)
	{
		return $"t:{moveInfo.TimeStamp:F3}, position:{VectorToString(moveInfo.Location)}, timeScale:{moveInfo.TimeScale}";
	}

	public void ReportMoveDataApplyInfo(float delayMs, float bufferTime, float originRtt)
	{
		string data = Json.Encode((object)new Dictionary<string, object>
		{
			{
				"udp_mode",
				CombatMessageModel.Instance.MoveSyncUdpMode
			},
			{
				"creature_id",
				CreatureDataComp.GetCreatureDataId()
			},
			{
				"pb_data_id",
				CreatureDataComp.GetPbDataId()
			},
			{
				"rtt",
				Net.Instance.RttMs
			},
			{
				"rtt_total",
				Net.Instance.RttMs + originRtt
			},
			{ "delay", delayMs },
			{ "buffer_time", bufferTime }
		}, (JsonSerializerOptions)null);
		CombatDebugController.Instance.DataReport("MOVE_SYNC_INFO", data);
	}

	public void ReportMoveDataDragDistance(float distance, bool toSelf)
	{
		string data = Json.Encode((object)new Dictionary<string, object>
		{
			{
				"udp_mode",
				CombatMessageModel.Instance.MoveSyncUdpMode
			},
			{
				"creature_id",
				CreatureDataComp.GetCreatureDataId()
			},
			{
				"pb_data_id",
				CreatureDataComp.GetPbDataId()
			},
			{
				"rtt",
				Net.Instance.RttMs
			},
			{ "to_self", toSelf },
			{ "distance", distance }
		}, (JsonSerializerOptions)null);
		CombatDebugController.Instance.DataReport("MOVE_SYNC_DRAG_DISTANCE", data);
	}

	public void ReportMoveDataBufferMissTime(float missTime)
	{
		string data = Json.Encode((object)new Dictionary<string, object>
		{
			{
				"udp_mode",
				CombatMessageModel.Instance.MoveSyncUdpMode
			},
			{
				"creature_id",
				CreatureDataComp.GetCreatureDataId()
			},
			{
				"pb_data_id",
				CreatureDataComp.GetPbDataId()
			},
			{
				"rtt",
				Net.Instance.RttMs
			},
			{ "miss_time", missTime }
		}, (JsonSerializerOptions)null);
		CombatDebugController.Instance.DataReport("MOVE_SYNC_BUFFER_MISS_TIME", data);
	}

	public void ReportMoveDataInnerBufferMissTime(float missTime)
	{
		string data = Json.Encode((object)new Dictionary<string, object>
		{
			{
				"udp_mode",
				CombatMessageModel.Instance.MoveSyncUdpMode
			},
			{
				"creature_id",
				CreatureDataComp.GetCreatureDataId()
			},
			{
				"pb_data_id",
				CreatureDataComp.GetPbDataId()
			},
			{
				"rtt",
				Net.Instance.RttMs
			},
			{ "miss_time", missTime }
		}, (JsonSerializerOptions)null);
		CombatDebugController.Instance.DataReport("MOVE_SYNC_INNER_BUFFER_MISS_TIME", data);
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		BaseMovementSyncComponent baseMovementSyncComponent = (BaseMovementSyncComponent)(object)componentTemplate;
		if (baseMovementSyncComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (baseMovementSyncComponent.TimeScaleComp == null)
		{
			TimeScaleComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TimeScaleComp), "TimeScaleComp"))
		{
			return false;
		}
		if (baseMovementSyncComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		if (baseMovementSyncComponent.CreatureDataComp == null)
		{
			CreatureDataComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComp), "CreatureDataComp"))
		{
			return false;
		}
		EnableMovementSyncInternal = baseMovementSyncComponent.EnableMovementSyncInternal;
		if (baseMovementSyncComponent.CacheBaseEntityHandle == null)
		{
			CacheBaseEntityHandle = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CacheBaseEntityHandle), "CacheBaseEntityHandle"))
		{
			return false;
		}
		if (baseMovementSyncComponent.CacheRelativeLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CacheRelativeLocation), "CacheRelativeLocation"))
		{
			return false;
		}
		if (baseMovementSyncComponent.CacheRelativeRotator != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CacheRelativeRotator), "CacheRelativeRotator"))
		{
			return false;
		}
		if (baseMovementSyncComponent.CacheFinalLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CacheFinalLocation), "CacheFinalLocation"))
		{
			return false;
		}
		if (baseMovementSyncComponent.CacheFinalRotator != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CacheFinalRotator), "CacheFinalRotator"))
		{
			return false;
		}
		if (baseMovementSyncComponent.CacheVelocity != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CacheVelocity), "CacheVelocity"))
		{
			return false;
		}
		ControllerPlayerId = baseMovementSyncComponent.ControllerPlayerId;
		if (baseMovementSyncComponent.TmpVector != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpVector), "TmpVector"))
		{
			return false;
		}
		if (baseMovementSyncComponent.TmpVector2 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpVector2), "TmpVector2"))
		{
			return false;
		}
		LastHasBaseMovement = baseMovementSyncComponent.LastHasBaseMovement;
		if (baseMovementSyncComponent.LastBasePlatform == null)
		{
			LastBasePlatform = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastBasePlatform), "LastBasePlatform"))
		{
			return false;
		}
		LastMoveAutonomousProxy = baseMovementSyncComponent.LastMoveAutonomousProxy;
		LastRelativeMove = baseMovementSyncComponent.LastRelativeMove;
		LastMove = baseMovementSyncComponent.LastMove;
		LastSendTime = baseMovementSyncComponent.LastSendTime;
		LastReceiveControllerPlayerId = baseMovementSyncComponent.LastReceiveControllerPlayerId;
		if (baseMovementSyncComponent.LastSendLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastSendLocation), "LastSendLocation"))
		{
			return false;
		}
		if (baseMovementSyncComponent.LastSendRotation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastSendRotation), "LastSendRotation"))
		{
			return false;
		}
		if (baseMovementSyncComponent.LastLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastLocation), "LastLocation"))
		{
			return false;
		}
		if (baseMovementSyncComponent.LastRotation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastRotation), "LastRotation"))
		{
			return false;
		}
		IsPending = baseMovementSyncComponent.IsPending;
		PendingTime = baseMovementSyncComponent.PendingTime;
		SingleModeSendInterval = baseMovementSyncComponent.SingleModeSendInterval;
		if (baseMovementSyncComponent.PendingMoveInfos == null)
		{
			PendingMoveInfos = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PendingMoveInfos), "PendingMoveInfos"))
		{
			return false;
		}
		if (baseMovementSyncComponent.LastReceiveMoveSample == null)
		{
			LastReceiveMoveSample = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastReceiveMoveSample), "LastReceiveMoveSample"))
		{
			return false;
		}
		if (baseMovementSyncComponent.LastApplyMoveSample == null)
		{
			LastApplyMoveSample = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastApplyMoveSample), "LastApplyMoveSample"))
		{
			return false;
		}
		if (baseMovementSyncComponent.LastMoveSample == null)
		{
			LastMoveSample = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastMoveSample), "LastMoveSample"))
		{
			return false;
		}
		LastApplyMoveSampleUsed = baseMovementSyncComponent.LastApplyMoveSampleUsed;
		NowLogicTickTime = baseMovementSyncComponent.NowLogicTickTime;
		LastLogicTickTime = baseMovementSyncComponent.LastLogicTickTime;
		LastApplyLogicTickTime = baseMovementSyncComponent.LastApplyLogicTickTime;
		Activated = baseMovementSyncComponent.Activated;
		PkgLastTimeScale = baseMovementSyncComponent.PkgLastTimeScale;
		if (baseMovementSyncComponent.ReplaySampleQueue != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ReplaySampleQueue), "ReplaySampleQueue"))
		{
			return false;
		}
		if (baseMovementSyncComponent.TmpLocation == null)
		{
			TmpLocation = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpLocation), "TmpLocation"))
		{
			return false;
		}
		if (baseMovementSyncComponent.TmpLocation2 == null)
		{
			TmpLocation2 = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpLocation2), "TmpLocation2"))
		{
			return false;
		}
		if (baseMovementSyncComponent.TmpRotation == null)
		{
			TmpRotation = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpRotation), "TmpRotation"))
		{
			return false;
		}
		return true;
	}
}
