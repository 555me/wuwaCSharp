using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Plot.Flow;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.Sequence.Qte;

public class SequenceQteManager
{
	private enum EDirection
	{
		Forward,
		Backward,
		Pause
	}

	private enum EQtePendingEventType
	{
		Start,
		AnimEnd,
		SectionEnd
	}

	private interface ISequenceQteStartData
	{
		int QteId { get; set; }

		int SubtitleId { get; set; }

		bool IsProgress { get; set; }

		bool IsGroupQte { get; set; }

		FFrameTime? StartFrame { get; set; }

		FFrameTime? EndFrame { get; set; }

		AActor? AttachActor { get; set; }

		QteSpineInfoProxy? SpineInfo { get; set; }

		bool IsUpdateWithProgress { get; set; }

		bool NeedPauseSequence { get; set; }

		List<MovieSceneSubQteParamsProxy>? SubQteParams { get; set; }
	}

	private class SequenceQteStartData : ISequenceQteStartData
	{
		public required int QteId { get; set; }

		public required int SubtitleId { get; set; }

		public required bool IsProgress { get; set; }

		public required bool IsGroupQte { get; set; }

		public FFrameTime? StartFrame { get; set; }

		public FFrameTime? EndFrame { get; set; }

		public AActor? AttachActor { get; set; }

		public QteSpineInfoProxy? SpineInfo { get; set; }

		public required bool IsUpdateWithProgress { get; set; }

		public required bool NeedPauseSequence { get; set; }

		public List<MovieSceneSubQteParamsProxy>? SubQteParams { get; set; }
	}

	private interface IPendingQteStartEvent : TPendingQteEvent
	{
		ISequenceQteStartData Data { get; set; }
	}

	private class PendingQteStartEvent : IPendingQteStartEvent, TPendingQteEvent
	{
		public required EQtePendingEventType Type { get; set; }

		public required ISequenceQteStartData Data { get; set; }
	}

	private interface IPendingQteAnimEndEvent : TPendingQteEvent
	{
		int QteId { get; set; }
	}

	private class PendingQteAnimEndEvent : IPendingQteAnimEndEvent, TPendingQteEvent
	{
		public required EQtePendingEventType Type { get; set; }

		public required int QteId { get; set; }
	}

	private interface IPendingQteSectionEndEvent : TPendingQteEvent
	{
		int QteId { get; set; }
	}

	private class PendingQteSectionEndEvent : IPendingQteSectionEndEvent, TPendingQteEvent
	{
		public required EQtePendingEventType Type { get; set; }

		public required int QteId { get; set; }
	}

	private interface TPendingQteEvent
	{
		EQtePendingEventType Type { get; set; }
	}

	private const string QTE_REASON = "QTE";

	private const string EnableInteractReason = "SequenceQte";

	private static readonly FName EventSpineAnimTag = new FName("EventSpineAnim");

	private readonly Dictionary<int, ISequenceCommonQteHandle> CurrentSequenceQte = new Dictionary<int, ISequenceCommonQteHandle>();

	private EDirection PlayDirection = EDirection.Pause;

	public UMovieSceneQteManager? QteManager;

	public Dictionary<int, int> PendingOptionResult = new Dictionary<int, int>();

	private int AfterTickHandleId;

	private readonly Queue<int> PendingFinishQteQueue = new Queue<int>(4);

	private readonly Queue<TPendingQteEvent> PendingQteEventQueue = new Queue<TPendingQteEvent>(4);

	private readonly HashSet<int> PendingReleaseQteIds = new HashSet<int>();

	public void Init()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		AfterTickHandleId = PlotController.Instance.AddAfterTick(OnTick);
		UWorldSubsystem subsystem = UKuroRenderingRuntimeBPPluginBPLibrary.GetSubsystem((UObject)(object)GlobalData.World, TSubclassOf<UWorldSubsystem>.op_Implicit(UMovieSceneDialogueSubsystem.StaticClass()));
		UMovieSceneDialogueSubsystem val = (UMovieSceneDialogueSubsystem)(object)((subsystem is UMovieSceneDialogueSubsystem) ? subsystem : null);
		QteManager = ((val != null) ? val.GetQteManager() : null);
		if (!ObjectUtils.IsValid((UObject)(object)QteManager))
		{
			FlowController.Instance.LogError("QteManager异常", default(ReadOnlySpan<(string, object)>));
			QteManager = null;
		}
	}

	public void Clear()
	{
		PlotController.Instance.RemoveAfterTick(AfterTickHandleId);
		if (CurrentSequenceQte.Count > 0)
		{
			foreach (KeyValuePair<int, ISequenceCommonQteHandle> item in CurrentSequenceQte)
			{
				_ = item.Key;
				item.Value.ForceStopSequenceQte();
			}
		}
		CurrentSequenceQte.Clear();
		CollectPendingStartQteIds();
		ReleasePendingQtes();
		PendingOptionResult.Clear();
		PendingQteEventQueue.Clear();
		PendingFinishQteQueue.Clear();
		QteManager = null;
	}

	public void EnqueueQteStart(FMovieSceneQteEventParam param)
	{
		PendingQteEventQueue.Push((TPendingQteEvent)new PendingQteStartEvent
		{
			Type = EQtePendingEventType.Start,
			Data = CreateQteStartData(param)
		});
	}

	public void EnqueueQteAnimEnd(int qteId)
	{
		PendingQteEventQueue.Push((TPendingQteEvent)new PendingQteAnimEndEvent
		{
			Type = EQtePendingEventType.AnimEnd,
			QteId = qteId
		});
	}

	public void EnqueueQteSectionEnd(int qteId)
	{
		PendingQteEventQueue.Push((TPendingQteEvent)new PendingQteSectionEndEvent
		{
			Type = EQtePendingEventType.SectionEnd,
			QteId = qteId
		});
	}

	public void EnqueueQteRelease(int qteId)
	{
		PendingReleaseQteIds.Add(qteId);
	}

	private ISequenceQteStartData CreateQteStartData(FMovieSceneQteEventParam param)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		bool flag = !param.IsTriggerType;
		FFrameTime startFrame = null;
		FFrameTime val = null;
		if (flag)
		{
			startFrame = new FFrameTime
			{
				FrameNumber = param.StartFrame.FrameNumber,
				SubFrame = param.StartFrame.SubFrame
			};
			val = new FFrameTime
			{
				FrameNumber = param.EndFrame.FrameNumber,
				SubFrame = param.EndFrame.SubFrame
			};
			FFrameNumber frameNumber = val.FrameNumber;
			frameNumber.Value -= 1;
		}
		return new SequenceQteStartData
		{
			QteId = param.QteId,
			SubtitleId = param.SubtitleId,
			IsProgress = flag,
			IsGroupQte = param.IsGroupQte,
			StartFrame = startFrame,
			EndFrame = val,
			AttachActor = param.AttachActor,
			SpineInfo = QteSpineInfoProxy.CreateQteSpineInfo(param.SpineInfo),
			IsUpdateWithProgress = param.IsUpdateWithProgress,
			NeedPauseSequence = param.NeedPauseSequence,
			SubQteParams = CreateSubQteParams(param.SubQteParams)
		};
	}

	private List<MovieSceneSubQteParamsProxy>? CreateSubQteParams(TArray<FMovieSceneSubQteParams>? @params)
	{
		if (@params == null || @params.Num() <= 0)
		{
			return null;
		}
		List<MovieSceneSubQteParamsProxy> list = new List<MovieSceneSubQteParamsProxy>();
		for (int i = 0; i < @params.Num(); i++)
		{
			FMovieSceneSubQteParams val = @params.Get(i);
			list.Add(new MovieSceneSubQteParamsProxy(val.SubQteId, QteSpineInfoProxy.CreateQteSpineInfo(val.SpineInfo)));
		}
		return list;
	}

	private void StartSequenceQte(ISequenceQteStartData data)
	{
		if (CurrentSequenceQte.Count > 0)
		{
			foreach (KeyValuePair<int, ISequenceCommonQteHandle> item in CurrentSequenceQte)
			{
				item.Value.ForceStopSequenceQte();
			}
			CurrentSequenceQte.Clear();
		}
		ISequenceCommonQteHandle sequenceCommonQteHandle = CreateQte(data.QteId, data.SubtitleId, data.IsProgress, data.IsGroupQte, data.StartFrame, data.EndFrame, data.AttachActor, data.SpineInfo, data.SubQteParams, data.IsUpdateWithProgress, data.NeedPauseSequence);
		if (sequenceCommonQteHandle == null)
		{
			UMovieSceneQteManager? qteManager = QteManager;
			if (qteManager != null)
			{
				qteManager.FinishQte(data.QteId);
			}
			Log.Instance.Error((ELogModule)115, (ELogAuthor)27, "[FlowSequence][PlotQte] Sequence Qte 失败", new ReadOnlySpan<(string, object)>(("QteId", (object)data.QteId)));
			return;
		}
		sequenceCommonQteHandle.SetEventSpineComponents(GetEventSpineComponents());
		CurrentSequenceQte[data.QteId] = sequenceCommonQteHandle;
		sequenceCommonQteHandle.OnBegin();
		if (SequenceModel.Instance.IsPlaying && sequenceCommonQteHandle.NeedPauseSequence)
		{
			if (sequenceCommonQteHandle.IsProgressQte)
			{
				ALevelSequenceActor? curLevelSeqActor = SequenceModel.Instance.CurLevelSeqActor;
				if (curLevelSeqActor != null)
				{
					ULevelSequencePlayer sequencePlayer = curLevelSeqActor.SequencePlayer;
					if (sequencePlayer != null)
					{
						((UMovieSceneSequencePlayer)sequencePlayer).PauseOnNextFrame();
					}
				}
			}
			else
			{
				SequenceController.Instance.PauseSequence("QTE");
			}
		}
		PlayDirection = EDirection.Pause;
		FlowController.Instance.EnableSkip(enable: false);
		PlotController.Instance.PlotViewManager.EnableInteractPlot(enable: false, true, "SequenceQte");
	}

	private List<USpineSkeletonAnimationComponent> GetEventSpineComponents()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		List<USpineSkeletonAnimationComponent> list = new List<USpineSkeletonAnimationComponent>();
		HashSet<USpineSkeletonAnimationComponent> hashSet = new HashSet<USpineSkeletonAnimationComponent>();
		int num = 0;
		int num2 = 0;
		ALevelSequenceActor? curLevelSeqActor = SequenceModel.Instance.CurLevelSeqActor;
		TArray<UObject> val = ((curLevelSeqActor != null) ? curLevelSeqActor.GetBindingByTag(EventSpineAnimTag, true) : null);
		if (val == null || val.Num() == 0)
		{
			return list;
		}
		for (int i = 0; i < val.Num(); i++)
		{
			UObject val2 = val.Get(i);
			AActor val3 = (AActor)(object)((val2 is AActor) ? val2 : null);
			if (val3 == null || !ObjectUtils.IsValid((UObject)(object)val3))
			{
				num++;
				continue;
			}
			TArray<UActorComponent> val4 = val3.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(USpineSkeletonAnimationComponent.StaticClass()));
			if (val4.Num() == 0)
			{
				num2++;
			}
			for (int j = 0; j < val4.Num(); j++)
			{
				UActorComponent val5 = val4.Get(j);
				USpineSkeletonAnimationComponent val6 = (USpineSkeletonAnimationComponent)(object)((val5 is USpineSkeletonAnimationComponent) ? val5 : null);
				if (val6 != null && ObjectUtils.IsValid((UObject)(object)val6) && hashSet.Add(val6))
				{
					list.Add(val6);
				}
			}
		}
		return list;
	}

	private void OnSequenceAnimFinished(int qteId)
	{
		if (CurrentSequenceQte.TryGetValue(qteId, out ISequenceCommonQteHandle value))
		{
			value.OnSequenceAnimFinished();
		}
	}

	public void OnSequenceQteFinished(int qteId)
	{
		if (CurrentSequenceQte.TryGetValue(qteId, out ISequenceCommonQteHandle value))
		{
			if (value.SubtitleId != -1)
			{
				PendingOptionResult[value.SubtitleId] = value.OptionIndex;
			}
			PendingFinishQteQueue.Push(qteId);
		}
	}

	private void HandleFinishSequenceQte(int qteId)
	{
		if (CurrentSequenceQte.TryGetValue(qteId, out ISequenceCommonQteHandle value))
		{
			if (!value.IsProgressQte || !value.NeedPauseSequence)
			{
				FinishSequenceAnim(qteId);
			}
			ResumeSequenceAfterQte(value);
			value.OnFinish();
			FlowController.Instance.EnableSkip(enable: true);
			PlotController.Instance.PlotViewManager.EnableInteractPlot(enable: true, true, "SequenceQte");
			CurrentSequenceQte.Remove(qteId);
		}
	}

	private void HandleQteSectionEnd(int qteId)
	{
		if (CurrentSequenceQte.TryGetValue(qteId, out ISequenceCommonQteHandle value))
		{
			value.ForceStopSequenceQte();
			ResumeSequenceAfterQte(value);
			FlowController.Instance.EnableSkip(enable: true);
			PlotController.Instance.PlotViewManager.EnableInteractPlot(enable: true, true, "SequenceQte");
			CurrentSequenceQte.Remove(qteId);
		}
	}

	public bool TryForcePlaySequence(int qteId)
	{
		if (!CurrentSequenceQte.TryGetValue(qteId, out ISequenceCommonQteHandle value) || !value.NeedPauseSequence || SequenceModel.Instance.State != ESequenceState.Playing)
		{
			return false;
		}
		ALevelSequenceActor? curLevelSeqActor = SequenceModel.Instance.CurLevelSeqActor;
		if (!ObjectUtils.IsValid((UObject)(object)((curLevelSeqActor != null) ? curLevelSeqActor.SequencePlayer : null)))
		{
			return false;
		}
		ResetPlayRate();
		ResumeSequenceAfterQte(value);
		return true;
	}

	private void ResumeSequenceAfterQte(ISequenceCommonQteHandle handle)
	{
		if (!SequenceModel.Instance.IsPlaying || !handle.NeedPauseSequence)
		{
			return;
		}
		if (handle.IsProgressQte)
		{
			ALevelSequenceActor? curLevelSeqActor = SequenceModel.Instance.CurLevelSeqActor;
			ULevelSequencePlayer obj = ((curLevelSeqActor != null) ? curLevelSeqActor.SequencePlayer : null);
			if (obj != null)
			{
				((UMovieSceneSequencePlayer)obj).CleanPauseOnFrame();
			}
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "Animation.ForbiddenEvaluateTwice 0", (APlayerController)null);
			if (obj != null)
			{
				((UMovieSceneSequencePlayer)obj).Play();
			}
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "Animation.ForbiddenEvaluateTwice 1", (APlayerController)null);
		}
		else
		{
			SequenceController.Instance.ResumeSequence("QTE");
		}
	}

	private void OnTick(float delta)
	{
		ReleasePendingQtes();
		HandlePendingQteEvents();
		if (CurrentSequenceQte.Count > 0)
		{
			foreach (KeyValuePair<int, ISequenceCommonQteHandle> item in CurrentSequenceQte)
			{
				item.Value.OnTick(delta);
			}
		}
		while (PendingFinishQteQueue.Size > 0)
		{
			int qteId = PendingFinishQteQueue.Pop();
			HandleFinishSequenceQte(qteId);
		}
	}

	private void CollectPendingStartQteIds()
	{
		while (PendingQteEventQueue.Size > 0)
		{
			TPendingQteEvent tPendingQteEvent = PendingQteEventQueue.Pop();
			if (tPendingQteEvent != null && tPendingQteEvent.Type == EQtePendingEventType.Start)
			{
				PendingReleaseQteIds.Add(((IPendingQteStartEvent)tPendingQteEvent).Data.QteId);
			}
		}
	}

	private void ReleasePendingQtes()
	{
		UMovieSceneQteManager qteManager = QteManager;
		if (!ObjectUtils.IsValid((UObject)(object)qteManager))
		{
			PendingReleaseQteIds.Clear();
			return;
		}
		foreach (int pendingReleaseQteId in PendingReleaseQteIds)
		{
			Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "[FlowSequence][PlotQte] 尝试释放未接管的原生Qte", new ReadOnlySpan<(string, object)>(("QteId", (object)pendingReleaseQteId)));
			qteManager.FinishQte(pendingReleaseQteId);
		}
		PendingReleaseQteIds.Clear();
	}

	private void HandlePendingQteEvents()
	{
		int num = PendingQteEventQueue.Size;
		while (num > 0)
		{
			num--;
			TPendingQteEvent tPendingQteEvent = PendingQteEventQueue.Pop();
			if (tPendingQteEvent != null)
			{
				switch (tPendingQteEvent.Type)
				{
				case EQtePendingEventType.Start:
					StartSequenceQte(((IPendingQteStartEvent)tPendingQteEvent).Data);
					break;
				case EQtePendingEventType.AnimEnd:
					OnSequenceAnimFinished(((IPendingQteAnimEndEvent)tPendingQteEvent).QteId);
					break;
				case EQtePendingEventType.SectionEnd:
					HandleQteSectionEnd(((IPendingQteSectionEndEvent)tPendingQteEvent).QteId);
					break;
				}
			}
		}
	}

	public void ForwardSequenceAnim(int id, float progress, FFrameTime? toFrame)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected Obj, but got Unknown
		UMovieSceneQteManager? qteManager = QteManager;
		if (qteManager != null)
		{
			qteManager.UpdateQte(id, true, progress);
		}
		if (!CurrentSequenceQte.TryGetValue(id, out ISequenceCommonQteHandle value) || !value.NeedPauseSequence || PlayDirection == EDirection.Forward)
		{
			return;
		}
		PlayDirection = EDirection.Forward;
		if ((UnrealScriptStructProxy)(object)toFrame != (UnrealScriptStructProxy)null && SequenceModel.Instance.IsPlaying)
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "Animation.ForbiddenEvaluateTwice 0", (APlayerController)null);
			ALevelSequenceActor? curLevelSeqActor = SequenceModel.Instance.CurLevelSeqActor;
			if (curLevelSeqActor != null)
			{
				((UMovieSceneSequencePlayer)curLevelSeqActor.SequencePlayer).PlayTo(new FMovieSceneSequencePlaybackParams
				{
					Frame = toFrame,
					PositionType = (EMovieScenePositionType)0,
					UpdateMethod = (EUpdatePositionMethod)0
				});
			}
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "Animation.ForbiddenEvaluateTwice 1", (APlayerController)null);
		}
	}

	public void BackwardSequenceAnim(int id, float progress, FFrameTime? toFrame)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected Obj, but got Unknown
		if (!CurrentSequenceQte.TryGetValue(id, out ISequenceCommonQteHandle value))
		{
			return;
		}
		UMovieSceneQteManager? qteManager = QteManager;
		if (qteManager != null)
		{
			qteManager.UpdateQte(id, false, progress);
		}
		if (!value.NeedPauseSequence || PlayDirection == EDirection.Backward)
		{
			return;
		}
		PlayDirection = EDirection.Backward;
		if (!((UnrealScriptStructProxy)(object)toFrame != (UnrealScriptStructProxy)null) || !SequenceModel.Instance.IsPlaying)
		{
			return;
		}
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "Animation.ForbiddenEvaluateTwice 0", (APlayerController)null);
		ALevelSequenceActor? curLevelSeqActor = SequenceModel.Instance.CurLevelSeqActor;
		if (curLevelSeqActor != null)
		{
			ULevelSequencePlayer sequencePlayer = curLevelSeqActor.SequencePlayer;
			if (sequencePlayer != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer).PlayTo(new FMovieSceneSequencePlaybackParams
				{
					Frame = toFrame,
					PositionType = (EMovieScenePositionType)0,
					UpdateMethod = (EUpdatePositionMethod)0
				});
			}
		}
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "Animation.ForbiddenEvaluateTwice 1", (APlayerController)null);
	}

	public void FinishSequenceAnim(int id)
	{
		if (CurrentSequenceQte.TryGetValue(id, out ISequenceCommonQteHandle _))
		{
			UMovieSceneQteManager? qteManager = QteManager;
			if (qteManager != null)
			{
				qteManager.FinishQte(id);
			}
		}
	}

	public void QteTriggerInput(int id)
	{
		if (CurrentSequenceQte.ContainsKey(id))
		{
			UMovieSceneQteManager? qteManager = QteManager;
			if (qteManager != null)
			{
				qteManager.QteTriggerInput(id);
			}
		}
	}

	public void SetPlayRate(float playRate)
	{
		if (!SequenceModel.Instance.IsPlaying)
		{
			return;
		}
		ALevelSequenceActor? curLevelSeqActor = SequenceModel.Instance.CurLevelSeqActor;
		if (curLevelSeqActor != null)
		{
			ULevelSequencePlayer sequencePlayer = curLevelSeqActor.SequencePlayer;
			if (sequencePlayer != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer).SetPlayRate(playRate);
			}
		}
	}

	public void ResetPlayRate()
	{
		if (!SequenceModel.Instance.IsPlaying)
		{
			return;
		}
		ALevelSequenceActor? curLevelSeqActor = SequenceModel.Instance.CurLevelSeqActor;
		if (curLevelSeqActor != null)
		{
			ULevelSequencePlayer sequencePlayer = curLevelSeqActor.SequencePlayer;
			if (sequencePlayer != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer).SetPlayRate(1f);
			}
		}
	}

	public ISequenceCommonQteHandle? CreateQte(int qteId, int subtitleId, bool isProgress, bool isGroup, FFrameTime? startFrame, FFrameTime? endFrame, AActor? attachActor, QteSpineInfoProxy? spineInfo, List<MovieSceneSubQteParamsProxy>? subQteParams, bool? isUpdateWithProgress, bool needPauseSequence)
	{
		CommonQteContextBase commonQteContextBase = ((!isGroup) ? CommonQteController.Instance.StartQte(qteId, null, null, EQteSource.Plot, new QteExtraParams
		{
			AttachTarget = attachActor
		}) : CommonQteController.Instance.StartQteGroup(qteId, null, null, EQteSource.Plot, new QteExtraParams
		{
			AttachTarget = attachActor
		}));
		if (commonQteContextBase == null)
		{
			return null;
		}
		ISequenceCommonQteHandle sequenceCommonQteHandle = null;
		if (commonQteContextBase.Type == ECommonQteContextType.SingleButtonLongPress)
		{
			sequenceCommonQteHandle = new SequenceQteLongPress(this, (CommonQteLongPressContext)commonQteContextBase);
		}
		else if (commonQteContextBase.Type == ECommonQteContextType.SingleButtonContinuousClick)
		{
			sequenceCommonQteHandle = new SequenceQteContinuousClick(this, (CommonQteContinuousClickContext)commonQteContextBase);
		}
		else if (commonQteContextBase.Type == ECommonQteContextType.SelectOption)
		{
			sequenceCommonQteHandle = new SequenceQteSelectOption(this, (CommonQteSelectOptionContext)commonQteContextBase);
		}
		else if (commonQteContextBase.Type != ECommonQteContextType.QteGroup)
		{
			if (commonQteContextBase.Type == ECommonQteContextType.SingleButtonDrag)
			{
				sequenceCommonQteHandle = new SequenceQteDrag(this, (CommonQteDragContext)commonQteContextBase);
			}
			else
			{
				sequenceCommonQteHandle = ((commonQteContextBase.Type != ECommonQteContextType.SingleButtonContinuousInput) ? ((ISequenceCommonQteHandle)new SequenceQteHandleBase<CommonQteContextBase>(this, commonQteContextBase)) : ((ISequenceCommonQteHandle)new SequenceQteContinuousInput(this, (CommonQteContinuousInputContext)commonQteContextBase)));
			}
		}
		else
		{
			sequenceCommonQteHandle = new SequenceQteGroup(this, (CommonQteGroupContext)commonQteContextBase);
			((SequenceQteGroup)sequenceCommonQteHandle).SetSubQteParams(subQteParams);
		}
		sequenceCommonQteHandle.SubtitleId = subtitleId;
		sequenceCommonQteHandle.IsProgressQte = isProgress;
		sequenceCommonQteHandle.SequenceQteStartRange = startFrame;
		sequenceCommonQteHandle.SequenceQteEndRange = endFrame;
		sequenceCommonQteHandle.SpineInfo = spineInfo;
		sequenceCommonQteHandle.IsUpdateWithProgress = isUpdateWithProgress == true;
		sequenceCommonQteHandle.NeedPauseSequence = needPauseSequence;
		return sequenceCommonQteHandle;
	}

	static SequenceQteManager()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
	}
}
