using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.NewWorld.SceneItem.RefCompController;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.Elevator;

public class ElevatorSequenceMoveStrategy : ElevatorMoveStrategyBase
{
	private readonly Dictionary<USkeletalMeshComponent, EVisibilityBasedAnimTickOption> AnimTickOriginalOptions = new Dictionary<USkeletalMeshComponent, EVisibilityBasedAnimTickOption>();

	private readonly List<USkeletalMeshComponent> SequenceSkeletalMeshes = new List<USkeletalMeshComponent>();

	private float AnnularMoveTargetTime;

	private bool CircularMove;

	private ULevelSequence? ElevatorSequence;

	private ALevelSequenceActor? ElevatorSequenceActor;

	private ILiftFloorSeqMarkConfig? FloorSeqMarkConfig;

	private List<string> FloorSeqMarks = new List<string>();

	private bool IsAnimTickOptimizeActive;

	private bool IsAnnularMoving;

	private bool IsInitializingFlag;

	private Action<string, AActor>? PendingRefActorReadyCallback;

	private float SeqAccumulatedTime;

	private float SeqPlayedTime;

	private float SeqTargetTime;

	private int SequenceLoadRequestId;

	public bool IsInitializing => IsInitializingFlag;

	private void SeekSequenceTo(float timeInSeconds)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		ALevelSequenceActor? elevatorSequenceActor = ElevatorSequenceActor;
		ULevelSequencePlayer val = ((elevatorSequenceActor != null) ? elevatorSequenceActor.SequencePlayer : null);
		if (val != null)
		{
			FMovieSceneSequencePlaybackParams val2 = new FMovieSceneSequencePlaybackParams();
			val2.Time = timeInSeconds;
			val2.PositionType = (EMovieScenePositionType)1;
			val2.UpdateMethod = (EUpdatePositionMethod)1;
			((UMovieSceneSequencePlayer)val).SetPlaybackPosition(val2);
		}
	}

	private void PlaySequenceTo(float timeInSeconds)
	{
		ALevelSequenceActor? elevatorSequenceActor = ElevatorSequenceActor;
		ULevelSequencePlayer val = ((elevatorSequenceActor != null) ? elevatorSequenceActor.SequencePlayer : null);
		if (val != null)
		{
			((UMovieSceneSequencePlayer)val).PlayToSeconds(timeInSeconds);
		}
	}

	private void SetSequencePositionSilently(float timeInSeconds)
	{
		ALevelSequenceActor? elevatorSequenceActor = ElevatorSequenceActor;
		ULevelSequencePlayer val = ((elevatorSequenceActor != null) ? elevatorSequenceActor.SequencePlayer : null);
		if (val != null)
		{
			UKuroAudioManualSequenceLibrary.Execute((UMovieSceneSequencePlayer)(object)val, false);
			PlaySequenceTo(timeInSeconds);
		}
	}

	private void DestroyAllSpawnedActors(ULevelSequencePlayer? player)
	{
		if (player == null)
		{
			return;
		}
		TArray<UObject> allSpawnedObjects = player.GetAllSpawnedObjects();
		if (allSpawnedObjects == null)
		{
			return;
		}
		for (int i = 0; i < allSpawnedObjects.Num(); i++)
		{
			UObject val = allSpawnedObjects.Get(i);
			if (val != null && ((UnrealObject)val).IsValid())
			{
				AActor val2 = (AActor)(object)((val is AActor) ? val : null);
				if (val2 != null)
				{
					val2.K2_DestroyActor();
				}
			}
		}
	}

	private void TickSequenceMove(float deltaSeconds)
	{
		ALevelSequenceActor? elevatorSequenceActor = ElevatorSequenceActor;
		ULevelSequencePlayer val = ((elevatorSequenceActor != null) ? elevatorSequenceActor.SequencePlayer : null);
		if (val != null)
		{
			UKuroAudioManualSequenceLibrary.Execute((UMovieSceneSequencePlayer)(object)val, ElevatorSequence != null && deltaSeconds > 0f);
		}
		if (ElevatorSequenceActor == null || ElevatorSequence == null)
		{
			SeqPlayedTime = SeqTargetTime;
			Log.Instance.Error((ELogModule)76, (ELogAuthor)80, "TickSequenceMove: ElevatorSequenceActor 或 ElevatorSequence 异常丢失", new ReadOnlySpan<(string, object)>(("EntityConfigId", (object)Ctx.EntityConfigId)));
			return;
		}
		float num = deltaSeconds * 0.001f;
		if (num <= 0f)
		{
			return;
		}
		float num2 = MathF.Abs(SeqTargetTime - SeqPlayedTime);
		if (num + 0.001f >= num2)
		{
			SeqPlayedTime = SeqTargetTime;
			SeqAccumulatedTime = 0f;
			PlaySequenceTo(SeqPlayedTime);
			return;
		}
		ClampStepResult clampStepResult = SequenceDriveHelper.ClampStep(num, SeqAccumulatedTime, num2);
		SeqAccumulatedTime = clampStepResult.NextAccumulated;
		if (clampStepResult.Step.HasValue)
		{
			if (clampStepResult.Step.Value + 0.001f >= num2)
			{
				SeqPlayedTime = SeqTargetTime;
			}
			else
			{
				int num3 = ((SeqTargetTime > SeqPlayedTime) ? 1 : (-1));
				SeqPlayedTime += clampStepResult.Step.Value * (float)num3;
			}
			PlaySequenceTo(SeqPlayedTime);
		}
	}

	private void SequenceMoveFinish(Action onMoveArrived)
	{
		SeqPlayedTime = SeqTargetTime;
		PlaySequenceTo(SeqTargetTime);
		if (IsAnnularMoving)
		{
			IsAnnularMoving = false;
			float timeInSeconds = (SeqPlayedTime = GetSequenceStartTime());
			SeqTargetTime = AnnularMoveTargetTime;
			SeqAccumulatedTime = 0f;
			SeekSequenceTo(timeInSeconds);
			if (IsSequenceTimeReached(SeqPlayedTime, SeqTargetTime))
			{
				OnMovePaused();
				ExitAnimTickState();
				onMoveArrived();
			}
		}
		else
		{
			OnMovePaused();
			ExitAnimTickState();
			onMoveArrived();
		}
	}

	private bool PlayElevatorSequence(string targetMark, bool circular)
	{
		if (ElevatorSequenceActor == null || ElevatorSequence == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray6<(string, object)> buffer = default;
			buffer[0] = ("EntityConfigId", Ctx.EntityConfigId);
			buffer[1] = ("CurFloor", Ctx.CurFloor);
			buffer[2] = ("TargetFloor", Ctx.TargetFloor);
			buffer[3] = ("TargetMark", targetMark);
			buffer[4] = ("SeqPlayedTime", SeqPlayedTime);
			buffer[5] = ("SeqTargetTime", SeqTargetTime);
			instance.Error((ELogModule)76, (ELogAuthor)80, "PlayElevatorSequence ElevatorSequenceActor未就绪", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		float? markTimeInSeconds = SequenceDriveHelper.GetMarkTimeInSeconds(ElevatorSequence, targetMark);
		if (!markTimeInSeconds.HasValue)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray6<(string, object)> buffer2 = default;
			buffer2[0] = ("EntityConfigId", Ctx.EntityConfigId);
			buffer2[1] = ("CurFloor", Ctx.CurFloor);
			buffer2[2] = ("TargetFloor", Ctx.TargetFloor);
			buffer2[3] = ("TargetMark", targetMark);
			buffer2[4] = ("SeqPlayedTime", SeqPlayedTime);
			buffer2[5] = ("SeqTargetTime", SeqTargetTime);
			instance2.Error((ELogModule)76, (ELogAuthor)80, "PlayElevatorSequence Mark配置非法", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		if ((Ctx.IsAnnular | circular) && ElevatorSequenceActor != null && markTimeInSeconds.Value < SeqPlayedTime - 0.001f)
		{
			IsAnnularMoving = true;
			AnnularMoveTargetTime = markTimeInSeconds.Value;
			SeqTargetTime = GetSequenceEndTime();
			SeqAccumulatedTime = 0f;
			return true;
		}
		IsAnnularMoving = false;
		SeqTargetTime = markTimeInSeconds.Value;
		SeqAccumulatedTime = 0f;
		return true;
	}

	private float GetSequenceStartTime()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		ALevelSequenceActor? elevatorSequenceActor = ElevatorSequenceActor;
		if (((elevatorSequenceActor != null) ? elevatorSequenceActor.SequencePlayer : null) == null)
		{
			return 0f;
		}
		FQualifiedFrameTime startTime = ((UMovieSceneSequencePlayer)ElevatorSequenceActor.SequencePlayer).GetStartTime();
		return ((float)startTime.Time.FrameNumber.Value + startTime.Time.SubFrame) * (float)startTime.Rate.Denominator / (float)startTime.Rate.Numerator;
	}

	private float GetSequenceEndTime()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		ALevelSequenceActor? elevatorSequenceActor = ElevatorSequenceActor;
		if (((elevatorSequenceActor != null) ? elevatorSequenceActor.SequencePlayer : null) == null)
		{
			return 0f;
		}
		FQualifiedFrameTime endTime = ((UMovieSceneSequencePlayer)ElevatorSequenceActor.SequencePlayer).GetEndTime();
		return ((float)endTime.Time.FrameNumber.Value + endTime.Time.SubFrame) * (float)endTime.Rate.Denominator / (float)endTime.Rate.Numerator;
	}

	private void ApplySequenceCenterOffset()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		if (ElevatorSequenceActor != null)
		{
			FVectorDouble val = new FVectorDouble();
			ULevelSequence sequence = ElevatorSequenceActor.GetSequence();
			if (((sequence != null) ? new bool?(sequence.D_GetCenterOffset(ref val)) : ((bool?)null)) != true)
			{
				val.Set(0.0, 0.0, 0.0);
			}
			ElevatorSequenceActor.bOverrideInstanceData = true;
			UObject defaultInstanceData = ElevatorSequenceActor.DefaultInstanceData;
			UDefaultLevelSequenceInstanceData val2 = (UDefaultLevelSequenceInstanceData)(object)((defaultInstanceData is UDefaultLevelSequenceInstanceData) ? defaultInstanceData : null);
			if (val2 != null)
			{
				FVector val3 = val.ToVector();
				val2.TransformOrigin = new FTransform(ref val3);
			}
		}
	}

	private bool IsSequenceTimeReached(float timeA, float timeB)
	{
		return MathF.Abs(timeA - timeB) <= 0.001f;
	}

	private void InitSequenceSkeletalMeshes()
	{
		SequenceSkeletalMeshes.Clear();
		ALevelSequenceActor? elevatorSequenceActor = ElevatorSequenceActor;
		ULevelSequencePlayer val = ((elevatorSequenceActor != null) ? elevatorSequenceActor.SequencePlayer : null);
		ULevelSequence elevatorSequence = ElevatorSequence;
		if (val == null || elevatorSequence == null)
		{
			return;
		}
		HashSet<USkeletalMeshComponent> collected = new HashSet<USkeletalMeshComponent>();
		TArray<UObject> allSpawnedObjects = val.GetAllSpawnedObjects();
		if (allSpawnedObjects != null)
		{
			for (int i = 0; i < allSpawnedObjects.Num(); i++)
			{
				collectFromActor(allSpawnedObjects.Get(i));
			}
		}
		List<AActor> list = Ctx.Entity.GetComponent<SceneItemReferenceComponent>()?.GetAllRefActors();
		if (list != null)
		{
			foreach (AActor item in list)
			{
				collectFromActor((UObject?)(object)item);
			}
		}
		foreach (USkeletalMeshComponent item2 in collected)
		{
			((UActorComponent)item2).SetTickGroup((ETickingGroup)5);
			SequenceSkeletalMeshes.Add(item2);
		}
		void collectFromActor(UObject? obj)
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			if (obj != null && ((UnrealObject)obj).IsValid())
			{
				AActor val2 = (AActor)(object)((obj is AActor) ? obj : null);
				if (val2 != null)
				{
					TArray<UActorComponent> val3 = val2.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
					for (int j = 0; j < val3.Num(); j++)
					{
						UActorComponent val4 = val3.Get(j);
						USkeletalMeshComponent val5 = (USkeletalMeshComponent)(object)((val4 is USkeletalMeshComponent) ? val4 : null);
						if (val5 != null)
						{
							collected.Add(val5);
						}
					}
				}
			}
		}
	}

	private void EnterAnimTickState()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (IsAnimTickOptimizeActive)
		{
			return;
		}
		IsAnimTickOptimizeActive = true;
		AnimTickOriginalOptions.Clear();
		foreach (USkeletalMeshComponent sequenceSkeletalMesh in SequenceSkeletalMeshes)
		{
			if (sequenceSkeletalMesh != null && ((UnrealObject)sequenceSkeletalMesh).IsValid())
			{
				AnimTickOriginalOptions[sequenceSkeletalMesh] = ((USkinnedMeshComponent)sequenceSkeletalMesh).VisibilityBasedAnimTickOption;
				((USkinnedMeshComponent)sequenceSkeletalMesh).VisibilityBasedAnimTickOption = (EVisibilityBasedAnimTickOption)0;
			}
		}
	}

	private void ExitAnimTickState()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (!IsAnimTickOptimizeActive)
		{
			return;
		}
		IsAnimTickOptimizeActive = false;
		foreach (var (val3, visibilityBasedAnimTickOption) in AnimTickOriginalOptions)
		{
			if (val3 != null && ((UnrealObject)val3).IsValid())
			{
				((USkinnedMeshComponent)val3).VisibilityBasedAnimTickOption = visibilityBasedAnimTickOption;
			}
		}
		AnimTickOriginalOptions.Clear();
	}

	private void ReleaseElevatorSequenceActor()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		ClearPendingRefActorReadyCallback();
		SequenceLoadRequestId++;
		if (ElevatorSequenceActor != null)
		{
			ULevelSequencePlayer sequencePlayer = ElevatorSequenceActor.SequencePlayer;
			if (sequencePlayer != null)
			{
				UKuroAudioManualSequenceLibrary.TearDown((UMovieSceneSequencePlayer)(object)sequencePlayer);
			}
			if (sequencePlayer != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer).Stop();
			}
			DestroyAllSpawnedActors(sequencePlayer);
			ALevelSequenceActor sequenceActor = ElevatorSequenceActor;
			TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				ActorSystem.Instance.Put("GamePlayElevatorComponent.ReleaseElevatorSequenceActor", (AActor)(object)sequenceActor, (TClearFunction)null);
			}), (Stat)null, (string)null);
			ElevatorSequenceActor = null;
		}
		ElevatorSequence = null;
	}

	private void LoadSequenceAsync(Action<ULevelSequence> callback)
	{
		ILiftFloorSeqMarkConfig? floorSeqMarkConfig = FloorSeqMarkConfig;
		string sequencePath = ((floorSeqMarkConfig != null) ? floorSeqMarkConfig.SequencePath : null);
		if (string.IsNullOrEmpty(sequencePath))
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)80, "LoadSequenceAsync 缺少SequencePath", new ReadOnlySpan<(string, object)>(("EntityConfigId", (object)Ctx.EntityConfigId)));
			return;
		}
		int requestId = ++SequenceLoadRequestId;
		ResourceSystem.Instance.LoadAsync<ULevelSequence>(sequencePath, (Action<ULevelSequence, string>)((ULevelSequence? loadedSequence, string _) =>
		{
			if (requestId == SequenceLoadRequestId)
			{
				if (loadedSequence == null || !((UnrealObject)loadedSequence).IsValid())
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("EntityConfigId", Ctx.EntityConfigId);
					buffer[1] = ("SequencePath", sequencePath);
					instance.Error((ELogModule)76, (ELogAuthor)80, "Sequence异步加载失败", (ReadOnlySpan<(string, object)>)buffer);
				}
				else
				{
					callback(loadedSequence);
				}
			}
		}), 100, "js_undefined");
	}

	private bool InitElevatorSequenceActor(ULevelSequence sequence)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (ElevatorSequenceActor != null)
		{
			return true;
		}
		ReleaseElevatorSequenceActor();
		ElevatorSequence = sequence;
		ElevatorSequenceActor = ActorSystem.Instance.Get<ALevelSequenceActor>(ALevelSequenceActor.StaticClass(), new FTransformDouble(), (AActor)null, false);
		if (ElevatorSequenceActor == null)
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)80, "获取LevelSequenceActor失败", new ReadOnlySpan<(string, object)>(("EntityConfigId", (object)Ctx.EntityConfigId)));
			return false;
		}
		ULevelSequencePlayer sequencePlayer = ElevatorSequenceActor.SequencePlayer;
		if (sequencePlayer != null)
		{
			UKuroAudioManualSequenceLibrary.Execute((UMovieSceneSequencePlayer)(object)sequencePlayer, false);
		}
		ElevatorSequenceActor.SetSequence(sequence);
		sequencePlayer = ElevatorSequenceActor.SequencePlayer;
		if (sequencePlayer != null)
		{
			UKuroAudioManualSequenceLibrary.Execute((UMovieSceneSequencePlayer)(object)sequencePlayer, false);
			((UMovieSceneSequencePlayer)sequencePlayer).Play();
			((UMovieSceneSequencePlayer)sequencePlayer).SetPlayRate(0f);
			((UMovieSceneSequencePlayer)sequencePlayer).Pause();
		}
		ApplySequenceCenterOffset();
		InitSequenceSkeletalMeshes();
		return true;
	}

	private void WaitRefActorsReady(Action onReady)
	{
		ClearPendingRefActorReadyCallback();
		SceneItemReferenceComponent refComp = Ctx.Entity.GetComponent<SceneItemReferenceComponent>();
		if (refComp == null)
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)80, "Sequence电梯不存在SceneItemReferenceComponent", new ReadOnlySpan<(string, object)>(("EntityConfigId", (object)Ctx.EntityConfigId)));
			return;
		}
		if (refComp.AllActorReady)
		{
			onReady();
			return;
		}
		Log.Instance.Info((ELogModule)76, (ELogAuthor)80, "Sequence电梯引用Actor未全部就绪, 等待加载完成", new ReadOnlySpan<(string, object)>(("EntityConfigId", (object)Ctx.EntityConfigId)));
		PendingRefActorReadyCallback = Callback;
		refComp.AddOnRefActorReadyCallback(PendingRefActorReadyCallback);
		void Callback(string actorKey, AActor actor)
		{
			if (refComp.AllActorReady)
			{
				ClearPendingRefActorReadyCallback();
				onReady();
			}
		}
	}

	private void ClearPendingRefActorReadyCallback()
	{
		if (PendingRefActorReadyCallback != null)
		{
			Ctx.Entity.GetComponent<SceneItemReferenceComponent>()?.RemoveOnRefActorReadyCallback(PendingRefActorReadyCallback);
			PendingRefActorReadyCallback = null;
		}
	}

	private void InitFloorSeqMarkConfig()
	{
		FloorSeqMarks = new List<string>();
		FloorSeqMarkConfig = Ctx.Entity.GetComponent<SceneItemReferenceComponent>()?.GetLiftFloorSeqMarkConfig();
		ILiftFloorSeqMarkConfig? floorSeqMarkConfig = FloorSeqMarkConfig;
		if (string.IsNullOrEmpty((floorSeqMarkConfig != null) ? floorSeqMarkConfig.SequencePath : null) || FloorSeqMarkConfig.FloorMarks == null || FloorSeqMarkConfig.FloorMarks.Count == 0)
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)80, "UseFloorSeqMarkMapping开启但SceneItemReferenceComponent映射配置缺失", new ReadOnlySpan<(string, object)>(("EntityConfigId", (object)Ctx.EntityConfigId)));
			return;
		}
		List<ILiftFloorSeqMark> list = new List<ILiftFloorSeqMark>();
		foreach (ILiftFloorSeqMark floorMark in FloorSeqMarkConfig.FloorMarks)
		{
			if (floorMark != null && floorMark.Floor != 0 && !string.IsNullOrEmpty(floorMark.Mark))
			{
				list.Add(floorMark);
			}
		}
		list.Sort((ILiftFloorSeqMark a, ILiftFloorSeqMark b) => a.Floor - b.Floor);
		if (list.Count == 0)
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)80, "FloorSeqMarkConfig中无有效楼层配置", new ReadOnlySpan<(string, object)>(("EntityConfigId", (object)Ctx.EntityConfigId)));
			return;
		}
		for (int num = 0; num < list.Count; num++)
		{
			int num2 = num + 1;
			if (list[num].Floor != num2)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("EntityConfigId", Ctx.EntityConfigId);
				buffer[1] = ("ExpectedFloor", num2);
				buffer[2] = ("ActualFloor", list[num].Floor);
				instance.Error((ELogModule)76, (ELogAuthor)80, "FloorSeqMarkConfig楼层配置非法, Floor必须从1开始且连续递增", (ReadOnlySpan<(string, object)>)buffer);
				return;
			}
		}
		FloorSeqMarks = new List<string>();
		foreach (ILiftFloorSeqMark item in list)
		{
			FloorSeqMarks.Add(item.Mark);
		}
	}

	private void JumpElevatorSequenceToInitFloor(Action? onComplete = null)
	{
		int initFloor = Ctx.CurFloor;
		string targetMark = GetFloorMark(initFloor);
		if (string.IsNullOrEmpty(targetMark))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityConfigId", Ctx.EntityConfigId);
			buffer[1] = ("InitFloor", initFloor);
			instance.Warn((ELogModule)76, (ELogAuthor)80, "JumpElevatorSequenceToInitFloor 找不到初始楼层对应Mark", (ReadOnlySpan<(string, object)>)buffer);
			onComplete?.Invoke();
			return;
		}
		LoadSequenceAsync((ULevelSequence loadedSequence) =>
		{
			WaitRefActorsReady(() =>
			{
				if (!InitElevatorSequenceActor(loadedSequence))
				{
					onComplete?.Invoke();
				}
				else
				{
					float? markTimeInSeconds = SequenceDriveHelper.GetMarkTimeInSeconds(loadedSequence, targetMark);
					if (!markTimeInSeconds.HasValue)
					{
						Log instance2 = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
						buffer2[0] = ("EntityConfigId", Ctx.EntityConfigId);
						buffer2[1] = ("Mark", targetMark);
						instance2.Error((ELogModule)76, (ELogAuthor)80, "JumpElevatorSequenceToInitFloor Mark配置非法", (ReadOnlySpan<(string, object)>)buffer2);
						onComplete?.Invoke();
					}
					else
					{
						SeqPlayedTime = markTimeInSeconds.Value;
						SeqTargetTime = markTimeInSeconds.Value;
						SetSequencePositionSilently(markTimeInSeconds.Value);
						Log instance3 = Log.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
						buffer3[0] = ("EntityConfigId", Ctx.EntityConfigId);
						buffer3[1] = ("InitFloor", initFloor);
						buffer3[2] = ("TargetTime", markTimeInSeconds);
						instance3.Info((ELogModule)76, (ELogAuthor)80, "JumpElevatorSequenceToInitFloor 完成", (ReadOnlySpan<(string, object)>)buffer3);
						onComplete?.Invoke();
					}
				}
			});
		});
	}

	private void PrepareSequenceMove(int targetFloor, Action onReady)
	{
		if (string.IsNullOrEmpty(GetFloorMark(targetFloor)))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("EntityConfigId", Ctx.EntityConfigId);
			buffer[1] = ("CurFloor", Ctx.CurFloor);
			buffer[2] = ("TargetFloor", targetFloor);
			buffer[3] = ("FloorSeqMarkCount", FloorSeqMarks.Count);
			instance.Error((ELogModule)76, (ELogAuthor)80, "电梯楼层-SeqMark映射缺少目标楼层Mark", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		LoadSequenceAsync((ULevelSequence loadedSequence) =>
		{
			WaitRefActorsReady(() =>
			{
				if (InitElevatorSequenceActor(loadedSequence))
				{
					onReady();
				}
			});
		});
	}

	public override bool OnBeforeEnterMoving()
	{
		bool circularMove = CircularMove;
		CircularMove = false;
		int targetFloor = Ctx.TargetFloor;
		string floorMark = GetFloorMark(targetFloor);
		if (string.IsNullOrEmpty(floorMark))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("EntityConfigId", Ctx.EntityConfigId);
			buffer[1] = ("CurFloor", Ctx.CurFloor);
			buffer[2] = ("TargetFloor", targetFloor);
			buffer[3] = ("FloorSeqMarkCount", FloorSeqMarks.Count);
			instance.Error((ELogModule)76, (ELogAuthor)80, "OnBeforeEnterMoving Failed, Missing Target Mark", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		return PlayElevatorSequence(floorMark, circularMove);
	}

	public override void OnEnterMovePhase()
	{
		EnterAnimTickState();
	}

	private string? GetFloorMark(int floor)
	{
		if (floor < 1 || floor > FloorSeqMarks.Count)
		{
			return null;
		}
		return FloorSeqMarks[floor - 1];
	}

	public override void InitFromConfig(LiftComponent config, ElevatorContext ctx, float _initLocationX, float _initLocationY, float _initLocationZ)
	{
		Ctx = ctx;
		if (config.StayPositions != null && config.StayPositions.Count > 0)
		{
			Log.Instance.Warn((ELogModule)76, (ELogAuthor)80, "Sequence电梯不应配置StayPositions, 已跳过", new ReadOnlySpan<(string, object)>(("EntityConfigId", (object)ctx.EntityConfigId)));
		}
	}

	public override void OnInit()
	{
		InitFloorSeqMarkConfig();
	}

	public override void OnStart(Action tryStartAutoRun)
	{
		IsInitializingFlag = true;
		JumpElevatorSequenceToInitFloor(() =>
		{
			IsInitializingFlag = false;
			tryStartAutoRun();
		});
	}

	public override void OnClear()
	{
		base.OnClear();
		CircularMove = false;
		IsAnnularMoving = false;
		AnnularMoveTargetTime = 0f;
		IsInitializingFlag = false;
		ExitAnimTickState();
		SequenceSkeletalMeshes.Clear();
		ReleaseElevatorSequenceActor();
	}

	public override void TickMove(float deltaSeconds)
	{
		TickSequenceMove(deltaSeconds);
	}

	public override void OnMovePaused()
	{
		ALevelSequenceActor? elevatorSequenceActor = ElevatorSequenceActor;
		ULevelSequencePlayer val = ((elevatorSequenceActor != null) ? elevatorSequenceActor.SequencePlayer : null);
		if (val != null)
		{
			UKuroAudioManualSequenceLibrary.Pause((UMovieSceneSequencePlayer)(object)val);
		}
	}

	public override void CheckAndFinishMove(Action onMoveArrived)
	{
		if (IsSequenceTimeReached(SeqPlayedTime, SeqTargetTime))
		{
			SequenceMoveFinish(onMoveArrived);
		}
	}

	public override void PrepareMoveToFloor(Action onReady)
	{
		PrepareSequenceMove(Ctx.TargetFloor, onReady);
	}

	public override int GetFloorCount()
	{
		return FloorSeqMarks.Count;
	}

	public override float GetMoveDuration()
	{
		float num = MathF.Abs(SeqTargetTime - SeqPlayedTime);
		if (!(num > 1000f))
		{
			return num;
		}
		return 1000f;
	}

	public ALevelSequenceActor? GetPlayingSequenceActor()
	{
		return ElevatorSequenceActor;
	}

	public void SetCircularMove(bool circular)
	{
		CircularMove = circular;
	}
}
