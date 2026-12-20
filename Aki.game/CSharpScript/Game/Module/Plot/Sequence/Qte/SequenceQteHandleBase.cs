using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.Sequence.Qte;

public class SequenceQteHandleBase<T> : ISequenceCommonQteHandle where T : CommonQteContextBase
{
	private class EventSpineTrackState
	{
		public required USpineSkeletonAnimationComponent Component;

		public required UTrackEntry Track;

		public required string AnimationName;

		public bool IsFrozen;

		public float Duration;
	}

	private const string EVENT_SUCCESS = "plot_seq_qte_success";

	private const string EVENT_FAIL = "plot_seq_qte_timeout";

	public const float PERCENT = 0.01f;

	private const float BLEND_OUT_TIME = 0.5f;

	protected readonly SequenceQteManager QteManager;

	protected readonly T Context;

	protected bool MarkSequenceQtePending;

	protected bool IsForceStop;

	protected float UpdateInterval;

	protected float Progress;

	protected float CacheProgress;

	protected float LastProgress;

	protected float ProgressLerpSpeed = -1f;

	protected float TickInterval;

	protected float TickCheckTime;

	protected bool HasFinished;

	protected bool HasCommonQteFinished;

	protected bool NeedTick;

	protected int SectionLength;

	protected int CacheResponseTimes;

	protected int ResponseTimes;

	protected float CacheSpineProgress;

	protected PlotSubtitleView? View;

	protected bool HasPlayProgressSpine;

	protected bool HasPlayStartSpine;

	private readonly HashSet<string> ActiveProgressSpineNames = new HashSet<string>();

	private readonly Dictionary<string, QteProgressSpineSegmentProxy> ActiveProgressSpineSegments = new Dictionary<string, QteProgressSpineSegmentProxy>();

	protected readonly HashSet<string> ResultSpineCheckList = new HashSet<string>();

	private readonly HashSet<USpineSkeletonAnimationComponent> EventSpineComponents = new HashSet<USpineSkeletonAnimationComponent>();

	private readonly Dictionary<USpineSkeletonAnimationComponent, EventSpineTrackState> EventSpineTracks = new Dictionary<USpineSkeletonAnimationComponent, EventSpineTrackState>();

	private readonly HashSet<UTrackEntry> PendingEventResultSpineTracks = new HashSet<UTrackEntry>();

	private readonly HashSet<string> MissingEventSpineAnimationNames = new HashSet<string>();

	public int SubtitleId { get; set; } = -1;

	public int OptionIndex { get; set; } = -1;

	public bool IsProgressQte { get; set; }

	public bool NeedPauseSequence { get; set; }

	public FFrameTime? SequenceQteStartRange { get; set; }

	public FFrameTime? SequenceQteEndRange { get; set; }

	public bool IsUpdateWithProgress { get; set; }

	public QteSpineInfoProxy? SpineInfo { get; set; }

	public SequenceQteHandleBase(SequenceQteManager qteManager, T context)
	{
		QteManager = qteManager;
		Context = context;
		Context.SuccessCallback = OnQteSucceed;
		Context.FailCallback = OnQteFailed;
	}

	public void SetEventSpineComponents(List<USpineSkeletonAnimationComponent> components)
	{
		EventSpineComponents.Clear();
		foreach (USpineSkeletonAnimationComponent component in components)
		{
			if (ObjectUtils.IsValid((UObject)(object)component))
			{
				EventSpineComponents.Add(component);
			}
		}
	}

	public void OnSequenceAnimFinished()
	{
		MarkSequenceQtePending = false;
		CheckFinish();
	}

	protected void OnQteSucceed(CommonQteContextBase? context)
	{
		AudioSystem.Instance.PostEvent("plot_seq_qte_success");
		OptionIndex = 0;
		OnCommonQteFinished();
	}

	protected void OnQteFailed(CommonQteContextBase? context)
	{
		OptionIndex = 1;
		AudioSystem.Instance.PostEvent("plot_seq_qte_timeout");
		OnCommonQteFinished();
	}

	public virtual void OnBegin()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (!NeedPauseSequence && IsProgressQte)
		{
			float playRate = Context.Config?.BaseConfig.TimeDilation ?? 1f;
			QteManager.SetPlayRate(playRate);
		}
		NeedTick = true;
		if (SpineInfo != null)
		{
			PlotController.Instance.PlotViewManager.RunWithPlotSubtitleView("RegisterQteSpineCallback", (PlotSubtitleView view) =>
			{
				//IL_0016: Unknown result type (might be due to invalid IL or missing references)
				//IL_0041: Unknown result type (might be due to invalid IL or missing references)
				if (SpineInfo == null || !NeedTick)
				{
					return UniTask.FromResult<object>((object)false);
				}
				View = view;
				View.RegisterCallback(OnSpineFinishedCallback);
				return UniTask.FromResult<object>((object)true);
			});
		}
		ProgressLerpSpeed = -1f;
		if (IsProgressQte)
		{
			SectionLength = SequenceQteEndRange.FrameNumber.Value - SequenceQteStartRange.FrameNumber.Value;
		}
	}

	public virtual void OnFinish()
	{
		ResultSpineCheckList.Clear();
		ReleaseAllEventSpines(IsForceStop);
		EventSpineComponents.Clear();
		MissingEventSpineAnimationNames.Clear();
		QteManager.ResetPlayRate();
		if (SpineInfo != null)
		{
			View?.RegisterCallback(null);
			View = null;
		}
	}

	public void ForceStopSequenceQte()
	{
		if (Context.IsActive())
		{
			Context.SuccessCallback = null;
			Context.FailCallback = null;
			CommonQteController.Instance.StopQte(Context.HandleId);
		}
		IsForceStop = true;
		NeedTick = false;
		QteManager.FinishSequenceAnim(Context.QteId);
		AudioSystem.Instance.SetRtpcValue("plot_seq_qte_time_scale", 1f, (Nullable)null);
		CloseAllSpine();
		OnFinish();
	}

	protected virtual void OnReceiveTick(float delta)
	{
		Progress = MathUtils.Instance.Clamp(Context.GetProgress(), 0f, 1f);
	}

	public void OnTick(float inDelta)
	{
		bool flag = CleanupInvalidEventSpines();
		if (!NeedTick)
		{
			if (flag)
			{
				CheckFinish();
			}
			return;
		}
		float num = inDelta;
		if (TickInterval > 0f)
		{
			TickCheckTime += inDelta;
			if (TickCheckTime < TickInterval)
			{
				return;
			}
			num = TickCheckTime;
			TickCheckTime = 0f;
		}
		LastProgress = CacheProgress;
		OnReceiveTick(num);
		if (ProgressLerpSpeed > 0f)
		{
			CacheProgress = MathUtils.Instance.InterpConstantTo(CacheProgress, Progress, num, ProgressLerpSpeed);
		}
		else
		{
			CacheProgress = Progress;
		}
		if (ResponseTimes > CacheResponseTimes)
		{
			QteManager.QteTriggerInput(Context.QteId);
		}
		CacheResponseTimes = ResponseTimes;
		UpdateSequenceQte(num);
		UpdateSpine();
		if (HasCommonQteFinished && CheckProgressFinish())
		{
			NeedTick = false;
			PlayResultSpine(!Context.IsFail());
			CheckFinish();
		}
	}

	protected virtual void UpdateSequenceQte(float delta)
	{
		if (CacheProgress > LastProgress)
		{
			QteManager.ForwardSequenceAnim(Context.QteId, CacheProgress, SequenceQteEndRange);
		}
		else if (CacheProgress < LastProgress)
		{
			if (NeedPauseSequence)
			{
				MarkSequenceQtePending = true;
			}
			QteManager.BackwardSequenceAnim(Context.QteId, CacheProgress, SequenceQteStartRange);
		}
		if (NeedPauseSequence && IsUpdateWithProgress && IsProgressQte && !(delta <= 0f))
		{
			float? num = Math.Abs(CacheProgress - LastProgress) * (float)SectionLength / SequenceModel.Instance.CurFrameRate * 1000f / delta;
			QteManager.SetPlayRate(num.GetValueOrDefault());
		}
	}

	protected void OnSpineFinishedCallback(string spineName)
	{
		if (ResultSpineCheckList.Remove(spineName) && ResultSpineCheckList.Count == 0 && PendingEventResultSpineTracks.Count == 0)
		{
			CheckFinish();
		}
	}

	private void OnEventSpineCompleteCallback(UTrackEntry? entry)
	{
		OnEventSpineFinishedCallback(entry, "Complete");
	}

	private void OnEventSpineInterruptCallback(UTrackEntry? entry)
	{
		OnEventSpineFinishedCallback(entry, "Interrupt");
	}

	private void OnEventSpineEndCallback(UTrackEntry? entry)
	{
		OnEventSpineFinishedCallback(entry, "End");
	}

	private void OnEventSpineDisposeCallback(UTrackEntry? entry)
	{
		OnEventSpineFinishedCallback(entry, "Dispose");
	}

	private void OnEventSpineFinishedCallback(UTrackEntry? entry, string eventName)
	{
		if (entry == null)
		{
			return;
		}
		foreach (EventSpineTrackState value in EventSpineTracks.Values)
		{
			if (value.Track == entry)
			{
				break;
			}
		}
		if (ObjectUtils.IsValid((UObject)(object)entry))
		{
			RemoveEventSpineCallbacks(entry);
		}
		if (PendingEventResultSpineTracks.Remove(entry) && ResultSpineCheckList.Count == 0 && PendingEventResultSpineTracks.Count == 0)
		{
			CheckFinish();
		}
	}

	protected virtual void OnCommonQteFinished()
	{
		HasCommonQteFinished = true;
		AudioSystem.Instance.SetRtpcValue("plot_seq_qte_time_scale", 1f, (Nullable)null);
		if (NeedPauseSequence)
		{
			QteManager.ResetPlayRate();
		}
		CheckFinish();
	}

	protected void UpdateSpine()
	{
		if (SpineInfo == null)
		{
			return;
		}
		HashSet<string> activeProgressSpineNames = GetActiveProgressSpineNames();
		if (activeProgressSpineNames.Count == 0)
		{
			PlayStartSpines();
			if (CacheProgress > 0f)
			{
				View?.ManualUpdateNiagara(SpineInfo.NiagaraParamNames, CacheProgress);
			}
		}
		else
		{
			CloseStartSpines();
			UpdateProgressSpineSegments(activeProgressSpineNames);
			View?.ManualUpdateNiagara(SpineInfo.NiagaraParamNames, CacheProgress);
		}
	}

	private HashSet<string> GetActiveProgressSpineNames()
	{
		HashSet<string> hashSet = new HashSet<string>();
		if (SpineInfo?.ProgressSpineSegments != null)
		{
			foreach (QteProgressSpineSegmentProxy progressSpineSegment in SpineInfo.ProgressSpineSegments)
			{
				if (!progressSpineSegment.IsActive(CacheProgress))
				{
					continue;
				}
				foreach (SpineDataProxy spine in progressSpineSegment.Spines)
				{
					if (!string.IsNullOrEmpty(spine.Name))
					{
						hashSet.Add(spine.Name);
					}
				}
			}
		}
		return hashSet;
	}

	private void UpdateProgressSpineSegments(HashSet<string> activeSpineNames)
	{
		CloseInactiveProgressSpines(activeSpineNames);
		if (SpineInfo?.ProgressSpineSegments != null)
		{
			foreach (QteProgressSpineSegmentProxy progressSpineSegment in SpineInfo.ProgressSpineSegments)
			{
				if (!progressSpineSegment.IsActive(CacheProgress))
				{
					continue;
				}
				foreach (SpineDataProxy spine in progressSpineSegment.Spines)
				{
					if (!string.IsNullOrEmpty(spine.Name))
					{
						if (!ActiveProgressSpineNames.Contains(spine.Name))
						{
							View?.PlaySonUiSpine(spine.Name, spine.NeedLoop == true, freeze: true, progressSpineSegment.BlendInTime);
							PlayEventSpine(spine.Name, spine.NeedLoop == true, freeze: true, progressSpineSegment.BlendInTime);
							ActiveProgressSpineNames.Add(spine.Name);
						}
						ActiveProgressSpineSegments[spine.Name] = progressSpineSegment;
						View?.UpdateSpineForQteByName(spine.Name, progressSpineSegment.GetSpineProgress(CacheProgress));
						UpdateEventSpine(spine.Name, progressSpineSegment.GetSpineProgress(CacheProgress));
					}
				}
			}
		}
		HasPlayProgressSpine = ActiveProgressSpineNames.Count > 0;
	}

	private void PlayStartSpines()
	{
		if (HasPlayProgressSpine)
		{
			CloseInactiveProgressSpines(new HashSet<string>());
			HasPlayProgressSpine = false;
		}
		if (HasPlayStartSpine)
		{
			return;
		}
		foreach (SpineDataProxy item in SpineInfo?.StartLoopSpines ?? new List<SpineDataProxy>())
		{
			View?.PlaySonUiSpine(item.Name, item.NeedLoop == true);
			PlayEventSpine(item.Name, item.NeedLoop == true, freeze: false, 0f);
		}
		HasPlayStartSpine = true;
	}

	private void CloseStartSpines()
	{
		if (HasPlayStartSpine)
		{
			CloseSpine(SpineInfo?.StartLoopSpines, 0.5f);
			HasPlayStartSpine = false;
		}
	}

	private void CloseInactiveProgressSpines(HashSet<string> activeSpineNames)
	{
		foreach (string item in new List<string>(ActiveProgressSpineNames))
		{
			if (!activeSpineNames.Contains(item))
			{
				ActiveProgressSpineSegments.TryGetValue(item, out QteProgressSpineSegmentProxy value);
				View?.CloseSpineAnimation(item, value?.BlendOutTime ?? 0f);
				CloseEventSpine(item, value?.BlendOutTime ?? 0f);
				ActiveProgressSpineNames.Remove(item);
				ActiveProgressSpineSegments.Remove(item);
			}
		}
	}

	protected void CloseSpine(List<SpineDataProxy>? spines, float blendOutTime = 0f)
	{
		if (spines == null)
		{
			return;
		}
		foreach (SpineDataProxy spine in spines)
		{
			View?.CloseSpineAnimation(spine.Name, blendOutTime);
			CloseEventSpine(spine.Name, blendOutTime);
		}
	}

	protected void CloseAllSpine()
	{
		if (SpineInfo != null)
		{
			CloseSpine(SpineInfo.GetProgressSpines());
			CloseSpine(SpineInfo.StartLoopSpines);
			CloseSpine(SpineInfo.EndSpine);
			CloseSpine(SpineInfo.SuccessSpine);
			CloseSpine(SpineInfo.FailSpine);
			ActiveProgressSpineNames.Clear();
			ActiveProgressSpineSegments.Clear();
			HasPlayProgressSpine = false;
			HasPlayStartSpine = false;
		}
	}

	protected void CloseProgressSpine()
	{
		if (SpineInfo != null)
		{
			if (HasPlayProgressSpine)
			{
				CloseSpine(SpineInfo.GetProgressSpines());
				ActiveProgressSpineNames.Clear();
				ActiveProgressSpineSegments.Clear();
				HasPlayProgressSpine = false;
			}
			if (HasPlayStartSpine)
			{
				CloseSpine(SpineInfo.StartLoopSpines);
				HasPlayStartSpine = false;
			}
		}
	}

	protected void PlayResultSpine(bool isSuccess, QteSpineInfoProxy? spineInfo = null)
	{
		if (spineInfo == null)
		{
			spineInfo = SpineInfo;
		}
		if (spineInfo == null)
		{
			return;
		}
		if (spineInfo == SpineInfo)
		{
			CloseProgressSpine();
		}
		List<SpineDataProxy> list = (isSuccess ? spineInfo.GetSuccessResultSpine() : spineInfo.GetFailResultSpine());
		if (list != null)
		{
			foreach (SpineDataProxy item in list)
			{
				if (string.IsNullOrEmpty(item.Name))
				{
					continue;
				}
				if (View != null)
				{
					if (View.RegisterCallback(OnSpineFinishedCallback) && spineInfo.WaitEndSpineFinish && item.NeedLoop != true)
					{
						ResultSpineCheckList.Add(item.Name);
					}
					if (!View.PlaySonUiSpine(item.Name, item.NeedLoop == true))
					{
						ResultSpineCheckList.Remove(item.Name);
					}
				}
				PlayEventSpine(item.Name, item.NeedLoop == true, freeze: false, 0f, spineInfo.WaitEndSpineFinish && item.NeedLoop != true);
			}
		}
		_ = ResultSpineCheckList.Count;
		_ = 0;
	}

	private void PlayEventSpine(string? spineName, bool isLoop, bool freeze, float blendInTime, bool waitForFinish = false)
	{
		if (string.IsNullOrEmpty(spineName))
		{
			return;
		}
		int num = 0;
		foreach (USpineSkeletonAnimationComponent item in new List<USpineSkeletonAnimationComponent>(EventSpineComponents))
		{
			if (!ObjectUtils.IsValid((UObject)(object)item))
			{
				EventSpineComponents.Remove(item);
				RemoveEventSpineTrack(item);
				continue;
			}
			if (!((USpineSkeletonComponent)item).HasAnimation(spineName))
			{
				num++;
				continue;
			}
			RemoveEventSpineTrack(item);
			UTrackEntry val = item.SetAnimation(0, spineName, isLoop);
			if (val != null && val.isValidAnimation())
			{
				val.SetMixDuration(blendInTime);
				val.SetTimeScale((float)((!freeze) ? 1 : 0));
				EventSpineTracks[item] = new EventSpineTrackState
				{
					Component = item,
					Track = val,
					AnimationName = spineName,
					IsFrozen = freeze,
					Duration = val.getAnimationDuration()
				};
				if (waitForFinish)
				{
					PendingEventResultSpineTracks.Add(val);
					val.AnimationComplete.Add((Action<UTrackEntry>)OnEventSpineCompleteCallback);
					val.AnimationInterrupt.Add((Action<UTrackEntry>)OnEventSpineInterruptCallback);
					val.AnimationEnd.Add((Action<UTrackEntry>)OnEventSpineEndCallback);
					val.AnimationDispose.Add((Action<UTrackEntry>)OnEventSpineDisposeCallback);
				}
			}
		}
		if (num > 0)
		{
			MissingEventSpineAnimationNames.Add(spineName);
		}
	}

	private void UpdateEventSpine(string spineName, float progress)
	{
		foreach (EventSpineTrackState value in EventSpineTracks.Values)
		{
			if (!(value.AnimationName != spineName) && value.IsFrozen && ObjectUtils.IsValid((UObject)(object)value.Component) && ObjectUtils.IsValid((UObject)(object)value.Track) && value.Track.isValidAnimation())
			{
				float num = value.Duration * progress;
				value.Track.SetTrackTime(num);
				value.Track.SetMixTime(num);
			}
		}
	}

	private void CloseEventSpine(string? spineName, float blendOutTime)
	{
		if (string.IsNullOrEmpty(spineName))
		{
			return;
		}
		foreach (EventSpineTrackState value in EventSpineTracks.Values)
		{
			if (!(value.AnimationName != spineName))
			{
				USpineSkeletonAnimationComponent component = value.Component;
				RemoveEventSpineTrack(component);
				if (ObjectUtils.IsValid((UObject)(object)component))
				{
					component.SetEmptyAnimation(0, blendOutTime);
				}
			}
		}
	}

	private void ReleaseAllEventSpines(bool closeAnimation)
	{
		foreach (EventSpineTrackState value in EventSpineTracks.Values)
		{
			USpineSkeletonAnimationComponent component = value.Component;
			RemoveEventSpineTrack(component);
			if (closeAnimation && ObjectUtils.IsValid((UObject)(object)component))
			{
				component.SetEmptyAnimation(0, 0f);
			}
		}
		EventSpineTracks.Clear();
		PendingEventResultSpineTracks.Clear();
	}

	private void RemoveEventSpineTrack(USpineSkeletonAnimationComponent component)
	{
		if (EventSpineTracks.Remove(component, out EventSpineTrackState value))
		{
			if (ObjectUtils.IsValid((UObject)(object)value.Track))
			{
				RemoveEventSpineCallbacks(value.Track);
			}
			PendingEventResultSpineTracks.Remove(value.Track);
		}
	}

	private void RemoveEventSpineCallbacks(UTrackEntry track)
	{
		track.AnimationComplete.Remove((Action<UTrackEntry>)OnEventSpineCompleteCallback);
		track.AnimationInterrupt.Remove((Action<UTrackEntry>)OnEventSpineInterruptCallback);
		track.AnimationEnd.Remove((Action<UTrackEntry>)OnEventSpineEndCallback);
		track.AnimationDispose.Remove((Action<UTrackEntry>)OnEventSpineDisposeCallback);
	}

	private bool CleanupInvalidEventSpines()
	{
		bool flag = false;
		foreach (EventSpineTrackState value in EventSpineTracks.Values)
		{
			if (!ObjectUtils.IsValid((UObject)(object)value.Component) || !ObjectUtils.IsValid((UObject)(object)value.Track) || !value.Track.isValidAnimation())
			{
				bool flag2 = PendingEventResultSpineTracks.Contains(value.Track);
				flag |= flag2;
				RemoveEventSpineTrack(value.Component);
				EventSpineComponents.Remove(value.Component);
			}
		}
		return flag;
	}

	protected void CheckFinish()
	{
		if (!HasFinished && IsSequenceQteFinished())
		{
			HasFinished = true;
			QteManager.OnSequenceQteFinished(Context.QteId);
		}
	}

	protected bool IsSequenceQteFinished()
	{
		if (IsForceStop)
		{
			return true;
		}
		if (ResultSpineCheckList.Count != 0)
		{
			return false;
		}
		if (PendingEventResultSpineTracks.Count != 0)
		{
			return false;
		}
		if (!CheckProgressFinish())
		{
			return false;
		}
		if (MarkSequenceQtePending)
		{
			return false;
		}
		if (Context.IsPending())
		{
			return false;
		}
		return true;
	}

	protected bool CheckProgressFinish()
	{
		return MathUtils.Instance.IsNearlyEqual((double)CacheProgress, (double)Progress, (double?)null);
	}
}
