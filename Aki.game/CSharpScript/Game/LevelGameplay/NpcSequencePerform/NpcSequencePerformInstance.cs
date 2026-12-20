using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.LevelGamePlay.SequencePlayback;
using CSharpScript.Game.Module.Plot;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.NpcSequencePerform;

public sealed class NpcSequencePerformInstance
{
	private readonly NpcSequencePerformController Controller;

	public readonly string Key;

	public readonly int Generation;

	public readonly string ControlKey;

	private NpcSequencePerformRequest CurrentRequest;

	private int CurrentItemIndex = -1;

	private readonly List<NpcSequencePendingEntry> PendingQueue = new List<NpcSequencePendingEntry>();

	private readonly HashSet<int> RegisteredActors = new HashSet<int>();

	private NpcSequencePerformRequest? PendingStartRequest;

	private ULevelSequence? PendingStartSequence;

	private string PendingStartSequencePath = "";

	private int PendingStartLoadId = -1;

	private int PendingStartLoadToken;

	private bool DropPendingStart;

	private ULevelSequence? Sequence;

	private int SequenceLoadId = -1;

	private int SequenceLoadToken;

	private WaitEntityTask? WaitTask;

	private int WaitToken;

	private bool EntitiesReady;

	private TimerHandle? PrepareRetryTimer;

	private bool PrepareRetryLogged;

	private NpcSequencePlayerAdapter? Player;

	private readonly Dictionary<string, LevelSequenceSegment> Segments = new Dictionary<string, LevelSequenceSegment>();

	private readonly List<NpcSequenceActorControl> Actors = new List<NpcSequenceActorControl>();

	private bool BoundaryReached;

	private bool LoopStopRequested;

	private bool PlayerStoppedExternally;

	private TimerHandle? ProcessTimer;

	private bool BlendOutStarting;

	private TimerHandle? BlendOutFinishTimer;

	public ENpcSequencePerformState State { get; private set; }

	public ENpcSequencePerformExitReason ExitReason { get; private set; }

	public int RequestId => CurrentRequest.RequestId;

	private NpcSequencePlayItem? CurrentPlayItem
	{
		get
		{
			if (CurrentItemIndex < 0 || CurrentItemIndex >= CurrentRequest.PlayItems.Count)
			{
				return null;
			}
			return CurrentRequest.PlayItems[CurrentItemIndex];
		}
	}

	private LevelSequenceSegment? CurrentSegment
	{
		get
		{
			NpcSequencePlayItem currentPlayItem = CurrentPlayItem;
			if (currentPlayItem == null)
			{
				return null;
			}
			if (!Segments.TryGetValue(currentPlayItem.Mark, out LevelSequenceSegment value))
			{
				return null;
			}
			return value;
		}
	}

	public NpcSequencePerformInstance(NpcSequencePerformController controller, int generation, NpcSequencePerformRequest request)
	{
		Controller = controller;
		Key = request.Key;
		Generation = generation;
		ControlKey = $"NpcSeqPerform:{request.Key}:{generation}";
		CurrentRequest = request;
	}

	internal bool HandleSet(NpcSequencePerformRequest request, string reason)
	{
		switch (State)
		{
		case ENpcSequencePerformState.Preparing:
			return ReplacePreparingRequest(request, reason);
		case ENpcSequencePerformState.Playing:
			return EnqueuePending(new NpcSequencePendingEntry(request), reason);
		case ENpcSequencePerformState.BlendingOut:
		case ENpcSequencePerformState.Releasing:
			SetPendingStartRequest(request, "退出期间收到同 Key 的 Set，" + reason);
			return true;
		default:
			LogWarn("实例已结束，忽略 Set", reason);
			return false;
		}
	}

	internal bool HandleRemove(string reason)
	{
		switch (State)
		{
		case ENpcSequencePerformState.Preparing:
			Exit(ENpcSequencePerformExitReason.PrepareCancelled, "准备阶段收到 Remove，" + reason, 0);
			return true;
		case ENpcSequencePerformState.Playing:
			return EnqueuePending(new NpcSequencePendingEntry(null), reason);
		case ENpcSequencePerformState.BlendingOut:
		case ENpcSequencePerformState.Releasing:
			if (PendingStartRequest != null)
			{
				LogInfo("退出期间收到 Remove，清除待启动请求", reason);
				ClearPendingStart();
			}
			return true;
		default:
			return true;
		}
	}

	internal void Exit(ENpcSequencePerformExitReason reason, string detail, int noRestartAiPbDataId)
	{
		if (State != ENpcSequencePerformState.Released)
		{
			if (reason == ENpcSequencePerformExitReason.ForceExit || reason == ENpcSequencePerformExitReason.WorldExit)
			{
				DropPendingStart = true;
			}
			if (State != ENpcSequencePerformState.Releasing)
			{
				EnterReleasing(reason, detail, noRestartAiPbDataId);
			}
		}
	}

	internal void Start(ULevelSequence? preloadedSequence, string reason)
	{
		LogInfo("创建表演实例，开始准备", $"{reason} PlayItems={CurrentRequest.GetPlayItemsText()} Actors={CurrentRequest.GetActorsText()}");
		foreach (int actor in CurrentRequest.Actors)
		{
			string otherOwnerKey = GetOtherOwnerKey(actor);
			if (otherOwnerKey != null)
			{
				FailPreparing("演员已属于其他 Key 的表演，整组不启动", -1, actor, "OwnerKey=" + otherOwnerKey);
				return;
			}
		}
		RefreshActorReservations();
		if (preloadedSequence != null && ((UnrealObject)preloadedSequence).IsValid())
		{
			Sequence = preloadedSequence;
		}
		else
		{
			BeginLoadSequence();
			if (State != ENpcSequencePerformState.Preparing)
			{
				return;
			}
		}
		BeginWaitEntities();
	}

	private bool ReplacePreparingRequest(NpcSequencePerformRequest request, string reason)
	{
		NpcSequencePerformRequest currentRequest = CurrentRequest;
		bool flag = currentRequest.SequencePath != request.SequencePath;
		bool flag2 = !currentRequest.HasSameActors(request);
		CurrentRequest = request;
		RefreshActorReservations();
		LogInfo("准备阶段替换计划", $"{reason} OldRequestId={currentRequest.RequestId} SequenceChanged={flag} ActorsChanged={flag2} PlayItems={request.GetPlayItemsText()} Actors={request.GetActorsText()}");
		if (flag)
		{
			BeginLoadSequence();
			if (State != ENpcSequencePerformState.Preparing)
			{
				return true;
			}
		}
		if (flag2)
		{
			BeginWaitEntities();
			if (State != ENpcSequencePerformState.Preparing)
			{
				return true;
			}
		}
		TryFinishPreparing();
		return true;
	}

	private void BeginLoadSequence()
	{
		CancelSequenceLoad();
		Sequence = null;
		int token = SequenceLoadToken;
		string sequencePath = CurrentRequest.SequencePath;
		bool callbackCalled = false;
		int num = ResourceSystem.Instance.LoadAsync<ULevelSequence>(sequencePath, (Action<ULevelSequence, string>)((ULevelSequence? sequence, string _) =>
		{
			callbackCalled = true;
			OnSequenceLoaded(token, sequence);
		}), 100, "js_undefined");
		if (!callbackCalled && token == SequenceLoadToken && num != -1)
		{
			SequenceLoadId = num;
		}
	}

	private void OnSequenceLoaded(int token, ULevelSequence? sequence)
	{
		if (token != SequenceLoadToken || State != ENpcSequencePerformState.Preparing)
		{
			return;
		}
		SequenceLoadId = -1;
		ULevelSequence? val = sequence;
		if (val == null || !((UnrealObject)val).IsValid())
		{
			FailPreparing("Sequence 资源加载失败", -1, 0, CurrentRequest.SequencePath);
			return;
		}
		PlotController.Instance.NextAfterTick((float _) =>
		{
			if (token == SequenceLoadToken && State == ENpcSequencePerformState.Preparing)
			{
				Sequence = sequence;
				TryFinishPreparing();
			}
		});
	}

	private void CancelSequenceLoad()
	{
		SequenceLoadToken++;
		if (SequenceLoadId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(SequenceLoadId);
			SequenceLoadId = -1;
		}
	}

	private void BeginWaitEntities()
	{
		CancelWaitEntities();
		EntitiesReady = false;
		int token = WaitToken;
		bool callbackCalled = false;
		WaitEntityTask waitEntityTask = WaitEntityTask.CreateWithPbDataId("NpcSequencePerform", CurrentRequest.Actors, (bool? result) =>
		{
			callbackCalled = true;
			OnEntitiesReady(token, result);
		}, -1, checkExist: false);
		if (waitEntityTask == null)
		{
			if (!callbackCalled)
			{
				FailPreparing("创建实体等待任务失败", -1, 0, "");
			}
		}
		else if (!callbackCalled && token == WaitToken)
		{
			WaitTask = waitEntityTask;
		}
	}

	private void OnEntitiesReady(int token, bool? result)
	{
		if (token == WaitToken && State == ENpcSequencePerformState.Preparing)
		{
			WaitTask = null;
			if (result != true)
			{
				FailPreparing("等待中的演员实体被移除", -1, 0, $"Result={result}");
			}
			else
			{
				EntitiesReady = true;
				TryFinishPreparing();
			}
		}
	}

	private void CancelWaitEntities()
	{
		WaitToken++;
		if (WaitTask != null)
		{
			WaitTask.Cancel();
			WaitTask = null;
		}
	}

	private void TryFinishPreparing()
	{
		ULevelSequence sequence = Sequence;
		if (State != ENpcSequencePerformState.Preparing || !EntitiesReady || sequence == null || !((UnrealObject)sequence).IsValid())
		{
			return;
		}
		NpcSequencePerformRequest currentRequest = CurrentRequest;
		List<string> warnings = new List<string>();
		List<NpcSequenceActorControl> list = new List<NpcSequenceActorControl>(currentRequest.Actors.Count);
		for (int i = 0; i < currentRequest.Actors.Count; i++)
		{
			int pbDataId = currentRequest.Actors[i];
			NpcSequenceActorControl npcSequenceActorControl = new NpcSequenceActorControl(this, i, pbDataId, CreatureModel.Instance.GetEntityByPbDataId(pbDataId));
			if (!npcSequenceActorControl.PrecheckEntity(out string reason, out bool shouldWait))
			{
				if (shouldWait)
				{
					SchedulePrepareRetry(i, pbDataId, reason);
				}
				else
				{
					FailPreparing("演员预检失败，整组不启动", i, pbDataId, reason);
				}
				return;
			}
			list.Add(npcSequenceActorControl);
		}
		NpcSequencePlayerAdapter npcSequencePlayerAdapter = (Player = new NpcSequencePlayerAdapter(this, sequence));
		if (!npcSequencePlayerAdapter.Create(out string error))
		{
			FailPreparing("创建播放器失败", -1, 0, error);
			return;
		}
		Controller.RegisterPlayer(npcSequencePlayerAdapter.PlayerIndex, this);
		if (!npcSequencePlayerAdapter.ParseSegments(Segments, warnings, out string error2))
		{
			FailPreparing("解析 Sequence Mark 失败", -1, 0, error2);
			return;
		}
		if (!ValidatePlayItems(currentRequest, out string error3))
		{
			FailPreparing("播放队列中的 Mark 无法解析为有效片段", -1, 0, error3);
			return;
		}
		List<AActor> list2 = CollectActorObjects(list);
		if (!npcSequencePlayerAdapter.BindSlots(list2, warnings, out string error4))
		{
			FailPreparing("槽位绑定失败", -1, 0, error4);
			return;
		}
		List<NpcSequenceAnimSlot> animSlots = new List<NpcSequenceAnimSlot>();
		for (int j = 0; j < list.Count; j++)
		{
			NpcSequenceActorControl npcSequenceActorControl2 = list[j];
			if (!npcSequencePlayerAdapter.CollectSlotAnimInfo(j, list2[j], animSlots, warnings, out string error5))
			{
				FailPreparing("演员资源预检失败，整组不启动", j, npcSequenceActorControl2.PbDataId, error5);
				return;
			}
			npcSequenceActorControl2.SetAnimSlots(animSlots);
		}
		LogResourceWarnings(warnings);
		foreach (NpcSequenceActorControl item in list)
		{
			LogPlacementWarnings(item);
		}
		foreach (NpcSequenceActorControl item2 in list)
		{
			item2.TakeOver(ControlKey);
			Actors.Add(item2);
		}
		EnablePlayerTickOptimize();
		TransitionTo(ENpcSequencePerformState.Playing, "资源、演员全部就绪");
		PlayItem(0);
	}

	private void FailPreparing(string message, int slotIndex, int pbDataId, string detail)
	{
		Log instance = Log.Instance;
		string text = "[NpcSequencePerform] " + message;
		_003C_003Ey__InlineArray7<(string, object)> buffer = default;
		buffer[0] = ("Key", Key);
		buffer[1] = ("Generation", Generation);
		buffer[2] = ("RequestId", CurrentRequest.RequestId);
		buffer[3] = ("Sequence", CurrentRequest.SequencePath);
		buffer[4] = ("Slot", (slotIndex >= 0) ? (slotIndex + 1) : 0);
		buffer[5] = ("PbDataId", pbDataId);
		buffer[6] = ("Detail", detail);
		instance.Error((ELogModule)189, (ELogAuthor)27, text, (ReadOnlySpan<(string, object)>)buffer);
		EnterReleasing(ENpcSequencePerformExitReason.PrepareFailed, message, 0);
	}

	private void SchedulePrepareRetry(int slotIndex, int pbDataId, string reason)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected Obj, but got Unknown
		if (PrepareRetryTimer == null)
		{
			if (!PrepareRetryLogged)
			{
				PrepareRetryLogged = true;
				LogInfo("演员尚未进入 Idle，稍后重新预检", $"Slot={slotIndex + 1} PbDataId={pbDataId} {reason}");
			}
			PrepareRetryTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				PrepareRetryTimer = null;
				TryFinishPreparing();
			}), 250f, (Stat)null, "NpcSequencePerform.PrepareRetry", true, 1f);
		}
	}

	private void CancelPrepareRetry()
	{
		if (PrepareRetryTimer != null)
		{
			TimerSystem.Instance.Remove(PrepareRetryTimer);
			PrepareRetryTimer = null;
		}
	}

	private bool ValidatePlayItems(NpcSequencePerformRequest request, out string error)
	{
		error = "";
		foreach (NpcSequencePlayItem playItem in request.PlayItems)
		{
			if (!Segments.ContainsKey(playItem.Mark))
			{
				error = "PlaySettings.Mark=" + playItem.Mark + " 在资源中不存在或无法解析有效区间";
				return false;
			}
		}
		return true;
	}

	private static List<AActor?> CollectActorObjects(List<NpcSequenceActorControl> controls)
	{
		List<AActor> list = new List<AActor>(controls.Count);
		foreach (NpcSequenceActorControl control in controls)
		{
			list.Add(control.GetActor());
		}
		return list;
	}

	private void EnablePlayerTickOptimize()
	{
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		int num4 = 0;
		foreach (NpcSequenceActorControl actor in Actors)
		{
			EntityHandle? handle = actor.Handle;
			object obj;
			if (handle == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = handle.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null);
			}
			BaseActorComponent baseActorComponent = (BaseActorComponent)obj;
			if (baseActorComponent != null && ((EntityComponent)baseActorComponent).Valid)
			{
				Vector actorLocationProxy = baseActorComponent.ActorLocationProxy;
				num += actorLocationProxy.X;
				num2 += actorLocationProxy.Y;
				num3 += actorLocationProxy.Z;
				num4++;
			}
		}
		if (num4 > 0)
		{
			Player?.EnableTickOptimize(num / (double)num4, num2 / (double)num4, num3 / (double)num4);
		}
	}

	private void PlayItem(int index)
	{
		NpcSequencePlayItem item = CurrentRequest.PlayItems[index];
		CurrentItemIndex = index;
		BoundaryReached = false;
		LoopStopRequested = false;
		if (!Segments.TryGetValue(item.Mark, out LevelSequenceSegment segment))
		{
			BeginFinalExit(ENpcSequencePerformExitReason.PlayerError, "片段 " + item.Mark + " 无法解析");
			return;
		}
		LogInfo("播放片段", $"Index={index} Mark={item.Mark} IsLoop={item.IsLoop} IsWait={item.IsWaitCurrentSequenceFinish} Range=[{segment.StartFrame:F3}, {segment.EndFrame:F3})");
		if (!PlayWithForbiddenEvaluateTwiceDisabled(() => Player?.PlaySegment(segment, item.IsLoop) ?? false))
		{
			BeginFinalExit(ENpcSequencePerformExitReason.PlayerError, "播放器无效");
		}
	}

	private void PlayWithForbiddenEvaluateTwiceDisabled(Action play)
	{
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "Animation.ForbiddenEvaluateTwice 0", (APlayerController)null);
		try
		{
			play();
		}
		finally
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "Animation.ForbiddenEvaluateTwice 1", (APlayerController)null);
		}
	}

	private T PlayWithForbiddenEvaluateTwiceDisabled<T>(Func<T> play)
	{
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "Animation.ForbiddenEvaluateTwice 0", (APlayerController)null);
		try
		{
			return play();
		}
		finally
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "Animation.ForbiddenEvaluateTwice 1", (APlayerController)null);
		}
	}

	internal void OnPlayerPause(NpcSequencePlayerAdapter player)
	{
		if (player == Player && State == ENpcSequencePerformState.Playing && !BoundaryReached)
		{
			LevelSequenceSegment currentSegment = CurrentSegment;
			if (currentSegment != null && player.GetCurrentFrame() < currentSegment.EndFrame - 0.001)
			{
				LogWarn("播放器在片段中途暂停，按片段边界处理", $"Frame={player.GetCurrentFrame():F3} End={currentSegment.EndFrame:F3}");
			}
			BoundaryReached = true;
			ScheduleProcess();
		}
	}

	internal void OnPlayerFinished(NpcSequencePlayerAdapter player)
	{
		if (player == Player && State == ENpcSequencePerformState.Playing && !BoundaryReached)
		{
			LevelSequenceSegment currentSegment = CurrentSegment;
			if (!player.IsPlaying() && (currentSegment == null || !(player.GetCurrentFrame() < currentSegment.EndFrame - 0.001)))
			{
				BoundaryReached = true;
				ScheduleProcess();
			}
		}
	}

	internal void OnPlayerStop(NpcSequencePlayerAdapter player)
	{
		if (player == Player && State == ENpcSequencePerformState.Playing)
		{
			LogWarn("播放器被外部停止，整组退出");
			PlayerStoppedExternally = true;
			ScheduleProcess();
		}
	}

	private void ScheduleProcess()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		if (ProcessTimer == null && State == ENpcSequencePerformState.Playing)
		{
			ProcessTimer = TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				ProcessTimer = null;
				ProcessPlaying();
			}), (Stat)null, "NpcSequencePerform.ProcessPlaying");
			if (ProcessTimer == null)
			{
				ProcessPlaying();
			}
		}
	}

	private void CancelProcessTimer()
	{
		if (ProcessTimer != null)
		{
			TimerSystem.Instance.Remove(ProcessTimer);
			ProcessTimer = null;
		}
	}

	private void ProcessPlaying()
	{
		if (State != ENpcSequencePerformState.Playing)
		{
			return;
		}
		if (!PlayerStoppedExternally)
		{
			NpcSequencePlayerAdapter? player = Player;
			if (player != null && player.IsValid())
			{
				while (PendingQueue.Count > 0)
				{
					NpcSequencePlayItem currentPlayItem = CurrentPlayItem;
					if (currentPlayItem != null && currentPlayItem.IsWaitCurrentSequenceFinish && !BoundaryReached)
					{
						break;
					}
					NpcSequencePendingEntry entry = PendingQueue[0];
					PendingQueue.RemoveAt(0);
					ApplyPendingEntry(entry);
					if (State != ENpcSequencePerformState.Playing)
					{
						return;
					}
				}
				NpcSequencePlayItem currentPlayItem2 = CurrentPlayItem;
				LevelSequenceSegment segment = CurrentSegment;
				if (currentPlayItem2 == null || segment == null)
				{
					BeginFinalExit(ENpcSequencePerformExitReason.PlayerError, "当前片段无效");
				}
				else if (PendingQueue.Count > 0)
				{
					if (currentPlayItem2.IsLoop && !LoopStopRequested)
					{
						LoopStopRequested = true;
						LogInfo("循环片段收到需要等待的请求，本轮结束后切换", "Mark=" + currentPlayItem2.Mark);
						if (!PlayWithForbiddenEvaluateTwiceDisabled(() => Player.StopLoopAtSegmentEnd(segment)))
						{
							BoundaryReached = true;
							ScheduleProcess();
						}
					}
				}
				else if (!BoundaryReached)
				{
					if (LoopStopRequested)
					{
						LoopStopRequested = false;
						PlayWithForbiddenEvaluateTwiceDisabled(() =>
						{
							Player.ResumeLoop(segment);
						});
					}
				}
				else
				{
					BoundaryReached = false;
					if (currentPlayItem2.IsLoop)
					{
						PlayItem(CurrentItemIndex);
					}
					else if (CurrentItemIndex + 1 < CurrentRequest.PlayItems.Count)
					{
						PlayItem(CurrentItemIndex + 1);
					}
					else
					{
						BeginFinalExit(ENpcSequencePerformExitReason.NaturalEnd, "有限队列全部播完");
					}
				}
				return;
			}
		}
		BeginFinalExit(ENpcSequencePerformExitReason.PlayerError, "播放器被外部停止或已失效");
	}

	private bool EnqueuePending(NpcSequencePendingEntry entry, string reason)
	{
		if (PendingQueue.Count > 0 && PendingQueue[PendingQueue.Count - 1].IsSame(entry))
		{
			LogInfo("与队尾相同的请求不重复入队", reason);
			return true;
		}
		if (PendingQueue.Count >= 8)
		{
			LogError("待生效队列已满，丢弃新请求", $"{reason} Max={8} IsRemove={entry.IsRemove} NewRequestId={entry.Request?.RequestId}");
			return false;
		}
		PendingQueue.Add(entry);
		RefreshActorReservations();
		NpcSequencePerformRequest request = entry.Request;
		LogInfo(entry.IsRemove ? "Remove 进入待生效队列" : "Set 进入待生效队列", (request == null) ? $"{reason} QueueCount={PendingQueue.Count}" : $"{reason} QueueCount={PendingQueue.Count} NewRequestId={request.RequestId} Sequence={request.SequencePath} PlayItems={request.GetPlayItemsText()} Actors={request.GetActorsText()}");
		ScheduleProcess();
		return true;
	}

	private void ApplyPendingEntry(NpcSequencePendingEntry entry)
	{
		ApplyPendingEntryCore(entry);
		RefreshActorReservations();
	}

	private void ApplyPendingEntryCore(NpcSequencePendingEntry entry)
	{
		NpcSequencePerformRequest request = entry.Request;
		if (request == null)
		{
			SetPendingStartRequest(CollectPendingStartFromQueue(null), "Remove 之后排队的 Set");
			PendingQueue.Clear();
			BeginFinalExit(ENpcSequencePerformExitReason.Remove, "Remove 生效");
		}
		else if (request.SequencePath != CurrentRequest.SequencePath)
		{
			SetPendingStartRequest(CollectPendingStartFromQueue(request), "同 Key 更换 Sequence 资源");
			PendingQueue.Clear();
			BeginFinalExit(ENpcSequencePerformExitReason.SequenceChanged, "同 Key 更换 Sequence 资源，按停止处理");
		}
		else
		{
			ApplySameSequenceRequest(request);
		}
	}

	private bool ApplySameSequenceRequest(NpcSequencePerformRequest request)
	{
		if (!ValidatePlayItems(request, out string error))
		{
			LogError("请求不生效，保留当前计划", $"NewRequestId={request.RequestId} {error}");
			return false;
		}
		if (!CurrentRequest.HasSameActors(request) && !ApplyActorChange(request))
		{
			return false;
		}
		int requestId = CurrentRequest.RequestId;
		CurrentRequest = request;
		LogInfo("请求生效，从新计划首项起播", $"OldRequestId={requestId} PlayItems={request.GetPlayItemsText()}");
		PlayItem(0);
		return true;
	}

	private bool ApplyActorChange(NpcSequencePerformRequest request)
	{
		NpcSequencePlayerAdapter player = Player;
		if (player == null || !player.IsValid())
		{
			return false;
		}
		List<NpcSequenceActorControl> list = new List<NpcSequenceActorControl>(request.Actors.Count);
		List<NpcSequenceActorControl> list2 = new List<NpcSequenceActorControl>();
		for (int i = 0; i < request.Actors.Count; i++)
		{
			int pbDataId = request.Actors[i];
			NpcSequenceActorControl npcSequenceActorControl = FindActorControl(pbDataId);
			if (npcSequenceActorControl != null)
			{
				list.Add(npcSequenceActorControl);
				continue;
			}
			NpcSequenceActorControl npcSequenceActorControl2 = new NpcSequenceActorControl(this, i, pbDataId, CreatureModel.Instance.GetEntityByPbDataId(pbDataId));
			if (!npcSequenceActorControl2.PrecheckEntity(out string reason, out bool _))
			{
				LogActorError(npcSequenceActorControl2, "新加入的演员预检失败，请求不生效，保留当前计划", $"NewRequestId={request.RequestId} {reason}");
				return false;
			}
			list.Add(npcSequenceActorControl2);
			list2.Add(npcSequenceActorControl2);
		}
		List<string> warnings = new List<string>();
		List<AActor> list3 = CollectActorObjects(list);
		if (!player.BindSlots(list3, warnings, out string error))
		{
			RestoreBindings(player);
			LogError("更换演员时槽位绑定失败，请求不生效，保留当前计划", $"NewRequestId={request.RequestId} {error}");
			return false;
		}
		List<List<NpcSequenceAnimSlot>> list4 = new List<List<NpcSequenceAnimSlot>>(list.Count);
		for (int j = 0; j < list.Count; j++)
		{
			List<NpcSequenceAnimSlot> list5 = new List<NpcSequenceAnimSlot>();
			if (!player.CollectSlotAnimInfo(j, list3[j], list5, warnings, out string error2))
			{
				RestoreBindings(player);
				LogActorError(list[j], "更换演员时资源预检失败，请求不生效，保留当前计划", $"NewRequestId={request.RequestId} {error2}");
				return false;
			}
			list4.Add(list5);
		}
		LogResourceWarnings(warnings);
		foreach (NpcSequenceActorControl actor in Actors)
		{
			if (!list.Contains(actor))
			{
				actor.Release(0.25f, restartAi: true, skipNetSync: false);
				LogActorInfo(actor, "演员被换下，已直接释放");
			}
		}
		foreach (NpcSequenceActorControl item in list2)
		{
			LogPlacementWarnings(item);
			item.TakeOver(ControlKey);
			LogActorInfo(item, "新加入的演员已接管");
		}
		Actors.Clear();
		for (int k = 0; k < list.Count; k++)
		{
			NpcSequenceActorControl npcSequenceActorControl3 = list[k];
			if (npcSequenceActorControl3.SlotIndex != k)
			{
				npcSequenceActorControl3.StopSeqAnimationForRebind(0.25f);
				LogActorInfo(npcSequenceActorControl3, "演员更换槽位", $"NewSlot={k + 1}");
			}
			npcSequenceActorControl3.SlotIndex = k;
			npcSequenceActorControl3.SetAnimSlots(list4[k]);
			Actors.Add(npcSequenceActorControl3);
		}
		return true;
	}

	private void RestoreBindings(NpcSequencePlayerAdapter player)
	{
		List<string> warnings = new List<string>();
		player.BindSlots(CollectActorObjects(Actors), warnings, out string _);
	}

	private NpcSequenceActorControl? FindActorControl(int pbDataId)
	{
		foreach (NpcSequenceActorControl actor in Actors)
		{
			if (actor.PbDataId == pbDataId)
			{
				return actor;
			}
		}
		return null;
	}

	private NpcSequencePerformRequest? CollectPendingStartFromQueue(NpcSequencePerformRequest? initial)
	{
		NpcSequencePerformRequest result = initial;
		foreach (NpcSequencePendingEntry item in PendingQueue)
		{
			result = item.Request;
		}
		return result;
	}

	private void BeginFinalExit(ENpcSequencePerformExitReason reason, string detail)
	{
		if (State == ENpcSequencePerformState.Playing)
		{
			CancelProcessTimer();
			if (PendingQueue.Count > 0)
			{
				SetPendingStartRequest(CollectPendingStartFromQueue(PendingStartRequest), "退出时仍在排队的请求");
				PendingQueue.Clear();
				RefreshActorReservations();
			}
			ExitReason = reason;
			TransitionTo(ENpcSequencePerformState.BlendingOut, detail);
			Player?.StopEvaluation();
			StartBlendOut();
		}
	}

	private void StartBlendOut()
	{
		BlendOutStarting = true;
		foreach (NpcSequenceActorControl actor in Actors)
		{
			if (actor.IsUsable)
			{
				NpcSequenceBlendOutConfig blendOut = CurrentRequest.GetBlendOut(actor.SlotIndex + 1);
				if (blendOut == null)
				{
					actor.StopSeqAnimation(0.25f);
					continue;
				}
				LogActorInfo(actor, "播放混出蒙太奇", $"MontageId={blendOut.MontageId}");
				actor.StartBlendOut(blendOut.MontageId);
			}
		}
		BlendOutStarting = false;
		CheckBlendOutFinished();
	}

	internal void OnActorBlendOutFinished(NpcSequenceActorControl control, string detail)
	{
		if (State == ENpcSequencePerformState.BlendingOut)
		{
			LogActorInfo(control, "演员混出结束", detail);
			CheckBlendOutFinished();
		}
	}

	private void CheckBlendOutFinished()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		if (State != ENpcSequencePerformState.BlendingOut || BlendOutStarting || BlendOutFinishTimer != null)
		{
			return;
		}
		foreach (NpcSequenceActorControl actor in Actors)
		{
			if (actor.IsBlendingOut)
			{
				return;
			}
		}
		BlendOutFinishTimer = TimerSystem.Instance.Next((TTimerAction)((float _) =>
		{
			BlendOutFinishTimer = null;
			if (State == ENpcSequencePerformState.BlendingOut)
			{
				EnterReleasing(ExitReason, "混出结束", 0);
			}
		}), (Stat)null, "NpcSequencePerform.BlendOutFinish");
		if (BlendOutFinishTimer == null)
		{
			EnterReleasing(ExitReason, "混出结束", 0);
		}
	}

	internal void OnActorRemoved(NpcSequenceActorControl control, ERemoveEntityType removeType)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		LogActorWarn(control, "演员实体被移除", $"RemoveType={removeType}");
		if (State == ENpcSequencePerformState.Playing || State == ENpcSequencePerformState.BlendingOut)
		{
			control.Release(0.2f, restartAi: false, skipNetSync: true);
			UnregisterActorIndex(control.PbDataId);
			if (State == ENpcSequencePerformState.Playing)
			{
				BeginFinalExit(ENpcSequencePerformExitReason.ActorInvalid, $"演员 {control.PbDataId} 失效，其余有效演员混出");
			}
			else
			{
				CheckBlendOutFinished();
			}
		}
	}

	private void EnterReleasing(ENpcSequencePerformExitReason reason, string detail, int noRestartAiPbDataId)
	{
		if (State != ENpcSequencePerformState.Releasing && State != ENpcSequencePerformState.Released)
		{
			if (ExitReason == ENpcSequencePerformExitReason.None || reason == ENpcSequencePerformExitReason.ForceExit || reason == ENpcSequencePerformExitReason.WorldExit)
			{
				ExitReason = reason;
			}
			TransitionTo(ENpcSequencePerformState.Releasing, detail);
			bool flag = reason == ENpcSequencePerformExitReason.WorldExit;
			Player?.StopEvaluation();
			CancelProcessTimer();
			CancelPrepareRetry();
			if (BlendOutFinishTimer != null)
			{
				TimerSystem.Instance.Remove(BlendOutFinishTimer);
				BlendOutFinishTimer = null;
			}
			CancelSequenceLoad();
			CancelWaitEntities();
			PendingQueue.Clear();
			if (DropPendingStart)
			{
				ClearPendingStart();
			}
			for (int num = Actors.Count - 1; num >= 0; num--)
			{
				NpcSequenceActorControl npcSequenceActorControl = Actors[num];
				bool restartAi = !flag && npcSequenceActorControl.PbDataId != noRestartAiPbDataId;
				npcSequenceActorControl.Release(0.2f, restartAi, flag);
				UnregisterActorIndex(npcSequenceActorControl.PbDataId);
			}
			Actors.Clear();
			NpcSequencePlayerAdapter player = Player;
			Player = null;
			if (player != null)
			{
				Controller.UnregisterPlayer(player.PlayerIndex, this);
				player.Release();
			}
			Segments.Clear();
			Sequence = null;
			UnregisterAllActorIndexes();
			if (DropPendingStart)
			{
				ClearPendingStart();
			}
			NpcSequencePerformRequest pendingStartRequest = PendingStartRequest;
			ULevelSequence preloadedSequence = ((pendingStartRequest != null && PendingStartSequencePath == pendingStartRequest.SequencePath) ? PendingStartSequence : null);
			PendingStartRequest = null;
			CancelPendingStartPreload();
			TransitionTo(ENpcSequencePerformState.Released, "清理完成");
			Controller.OnInstanceReleased(this, pendingStartRequest, preloadedSequence);
		}
	}

	private void SetPendingStartRequest(NpcSequencePerformRequest? request, string reason)
	{
		if (request == null)
		{
			ClearPendingStart();
			return;
		}
		if (DropPendingStart)
		{
			LogInfo("实例正在强制退出，丢弃待启动请求", $"{reason} NewRequestId={request.RequestId}");
			return;
		}
		PendingStartRequest = request;
		RefreshActorReservations();
		LogInfo("记为待启动请求，旧实例释放后创建新实例", $"{reason} NewRequestId={request.RequestId} Sequence={request.SequencePath} PlayItems={request.GetPlayItemsText()} Actors={request.GetActorsText()}");
		string sequencePath = request.SequencePath;
		ULevelSequence? sequence = Sequence;
		if (sequence != null && ((UnrealObject)sequence).IsValid() && CurrentRequest.SequencePath == sequencePath)
		{
			CancelPendingStartPreload();
			PendingStartSequence = Sequence;
			PendingStartSequencePath = sequencePath;
			return;
		}
		if (PendingStartSequencePath == sequencePath)
		{
			ULevelSequence? pendingStartSequence = PendingStartSequence;
			if ((pendingStartSequence != null && ((UnrealObject)pendingStartSequence).IsValid()) || PendingStartLoadId != -1)
			{
				return;
			}
		}
		CancelPendingStartPreload();
		PendingStartSequencePath = sequencePath;
		int token = PendingStartLoadToken;
		bool callbackCalled = false;
		int num = ResourceSystem.Instance.LoadAsync<ULevelSequence>(sequencePath, (Action<ULevelSequence, string>)((ULevelSequence? val, string _) =>
		{
			callbackCalled = true;
			if (token == PendingStartLoadToken)
			{
				PendingStartLoadId = -1;
				PendingStartSequence = ((val != null && ((UnrealObject)val).IsValid()) ? val : null);
			}
		}), 100, "js_undefined");
		if (!callbackCalled && token == PendingStartLoadToken && num != -1)
		{
			PendingStartLoadId = num;
		}
	}

	private void ClearPendingStart()
	{
		PendingStartRequest = null;
		CancelPendingStartPreload();
		RefreshActorReservations();
	}

	private void CancelPendingStartPreload()
	{
		PendingStartLoadToken++;
		if (PendingStartLoadId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(PendingStartLoadId);
			PendingStartLoadId = -1;
		}
		PendingStartSequence = null;
		PendingStartSequencePath = "";
	}

	internal string? GetOtherOwnerKey(int pbDataId)
	{
		NpcSequencePerformInstance actorOwner = Controller.GetActorOwner(pbDataId);
		if (actorOwner == null || actorOwner == this)
		{
			return null;
		}
		return actorOwner.Key;
	}

	private void RefreshActorReservations()
	{
		if (State == ENpcSequencePerformState.Releasing || State == ENpcSequencePerformState.Released)
		{
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		if (State == ENpcSequencePerformState.Preparing)
		{
			hashSet.UnionWith(CurrentRequest.Actors);
		}
		else
		{
			foreach (NpcSequenceActorControl actor in Actors)
			{
				if (!actor.IsReleased)
				{
					hashSet.Add(actor.PbDataId);
				}
			}
		}
		foreach (NpcSequencePendingEntry item in PendingQueue)
		{
			if (item.Request != null)
			{
				hashSet.UnionWith(item.Request.Actors);
			}
		}
		if (PendingStartRequest != null)
		{
			hashSet.UnionWith(PendingStartRequest.Actors);
		}
		if (RegisteredActors.Count > 0)
		{
			List<int> list = new List<int>();
			foreach (int registeredActor in RegisteredActors)
			{
				if (!hashSet.Contains(registeredActor))
				{
					list.Add(registeredActor);
				}
			}
			foreach (int item2 in list)
			{
				UnregisterActorIndex(item2);
			}
		}
		foreach (int item3 in hashSet)
		{
			NpcSequencePerformInstance actorOwner = Controller.GetActorOwner(item3);
			if (actorOwner == null)
			{
				Controller.RegisterActor(item3, this);
				RegisteredActors.Add(item3);
			}
			else if (actorOwner == this)
			{
				RegisteredActors.Add(item3);
			}
		}
	}

	private void UnregisterActorIndex(int pbDataId)
	{
		Controller.UnregisterActor(pbDataId, this);
		RegisteredActors.Remove(pbDataId);
	}

	private void UnregisterAllActorIndexes()
	{
		foreach (int registeredActor in RegisteredActors)
		{
			Controller.UnregisterActor(registeredActor, this);
		}
		RegisteredActors.Clear();
	}

	private void TransitionTo(ENpcSequencePerformState newState, string detail)
	{
		ENpcSequencePerformState state = State;
		State = newState;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray8<(string, object)> buffer = default;
		buffer[0] = ("Key", Key);
		buffer[1] = ("Generation", Generation);
		buffer[2] = ("RequestId", CurrentRequest.RequestId);
		buffer[3] = ("Sequence", CurrentRequest.SequencePath);
		buffer[4] = ("From", state);
		buffer[5] = ("To", newState);
		buffer[6] = ("ExitReason", ExitReason);
		buffer[7] = ("Detail", detail);
		instance.Info((ELogModule)189, (ELogAuthor)27, "[NpcSequencePerform] 状态变化", (ReadOnlySpan<(string, object)>)buffer);
	}

	internal void LogInfo(string message, string detail = "")
	{
		Log instance = Log.Instance;
		string text = "[NpcSequencePerform] " + message;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("Key", Key);
		buffer[1] = ("Generation", Generation);
		buffer[2] = ("RequestId", CurrentRequest.RequestId);
		buffer[3] = ("State", State);
		buffer[4] = ("Detail", detail);
		instance.Info((ELogModule)189, (ELogAuthor)27, text, (ReadOnlySpan<(string, object)>)buffer);
	}

	internal void LogWarn(string message, string detail = "")
	{
		Log instance = Log.Instance;
		string text = "[NpcSequencePerform] " + message;
		_003C_003Ey__InlineArray6<(string, object)> buffer = default;
		buffer[0] = ("Key", Key);
		buffer[1] = ("Generation", Generation);
		buffer[2] = ("RequestId", CurrentRequest.RequestId);
		buffer[3] = ("State", State);
		buffer[4] = ("Sequence", CurrentRequest.SequencePath);
		buffer[5] = ("Detail", detail);
		instance.Warn((ELogModule)189, (ELogAuthor)27, text, (ReadOnlySpan<(string, object)>)buffer);
	}

	internal void LogError(string message, string detail = "")
	{
		Log instance = Log.Instance;
		string text = "[NpcSequencePerform] " + message;
		_003C_003Ey__InlineArray6<(string, object)> buffer = default;
		buffer[0] = ("Key", Key);
		buffer[1] = ("Generation", Generation);
		buffer[2] = ("RequestId", CurrentRequest.RequestId);
		buffer[3] = ("State", State);
		buffer[4] = ("Sequence", CurrentRequest.SequencePath);
		buffer[5] = ("Detail", detail);
		instance.Error((ELogModule)189, (ELogAuthor)27, text, (ReadOnlySpan<(string, object)>)buffer);
	}

	internal void LogActorInfo(NpcSequenceActorControl control, string message, string detail = "")
	{
		Log instance = Log.Instance;
		string text = "[NpcSequencePerform] " + message;
		_003C_003Ey__InlineArray6<(string, object)> buffer = default;
		buffer[0] = ("Key", Key);
		buffer[1] = ("Generation", Generation);
		buffer[2] = ("RequestId", CurrentRequest.RequestId);
		buffer[3] = ("Slot", control.SlotIndex + 1);
		buffer[4] = ("PbDataId", control.PbDataId);
		buffer[5] = ("Detail", detail);
		instance.Info((ELogModule)189, (ELogAuthor)27, text, (ReadOnlySpan<(string, object)>)buffer);
	}

	internal void LogActorWarn(NpcSequenceActorControl control, string message, string detail = "")
	{
		Log instance = Log.Instance;
		string text = "[NpcSequencePerform] " + message;
		_003C_003Ey__InlineArray7<(string, object)> buffer = default;
		buffer[0] = ("Key", Key);
		buffer[1] = ("Generation", Generation);
		buffer[2] = ("RequestId", CurrentRequest.RequestId);
		buffer[3] = ("State", State);
		buffer[4] = ("Slot", control.SlotIndex + 1);
		buffer[5] = ("PbDataId", control.PbDataId);
		buffer[6] = ("Detail", detail);
		instance.Warn((ELogModule)189, (ELogAuthor)27, text, (ReadOnlySpan<(string, object)>)buffer);
	}

	internal void LogActorError(NpcSequenceActorControl control, string message, string detail = "")
	{
		Log instance = Log.Instance;
		string text = "[NpcSequencePerform] " + message;
		_003C_003Ey__InlineArray8<(string, object)> buffer = default;
		buffer[0] = ("Key", Key);
		buffer[1] = ("Generation", Generation);
		buffer[2] = ("RequestId", CurrentRequest.RequestId);
		buffer[3] = ("State", State);
		buffer[4] = ("Sequence", CurrentRequest.SequencePath);
		buffer[5] = ("Slot", control.SlotIndex + 1);
		buffer[6] = ("PbDataId", control.PbDataId);
		buffer[7] = ("Detail", detail);
		instance.Error((ELogModule)189, (ELogAuthor)27, text, (ReadOnlySpan<(string, object)>)buffer);
	}

	private void LogResourceWarnings(List<string> warnings)
	{
		if (warnings.Count != 0)
		{
			LogWarn("Sequence 资源不符合规范（仅告警）", string.Join("；", warnings));
			warnings.Clear();
		}
	}

	private void LogPlacementWarnings(NpcSequenceActorControl control)
	{
		List<string> list = new List<string>();
		control.CollectPlacementWarnings(list);
		if (list.Count > 0)
		{
			LogActorWarn(control, "参演 NPC 不符合投放规范（仅告警，不拒绝启动）", string.Join("；", list));
		}
	}
}
