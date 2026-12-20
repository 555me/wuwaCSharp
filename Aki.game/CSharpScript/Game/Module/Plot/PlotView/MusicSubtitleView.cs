using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Plot.Sequence;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView;

public class MusicSubtitleView : UiTickViewBase
{
	private enum EChildComp
	{
		OriginSubtitleTxt,
		TranslationSubtitleTxt
	}

	private const string HIDE_ORIGIN_LABEL = "{KeepOrigin}";

	private const int AUDIO_SYNC_TIME = 1000;

	private const int LAG_TIME = 100;

	private readonly List<SubtitleConfigProxy> SubtitleConfigList = new List<SubtitleConfigProxy>();

	private float CurrentTime;

	private SubtitleConfigProxy? CurrentSubtitleProxy;

	private float TimeSinceLastCorrection;

	private bool IsPlaying;

	private bool IsStopped;

	private float AudioStartTime = -1f;

	private bool InVideo;

	private readonly MusicSubtitleManager.IMusicSubtitleViewListener AudioListener;

	private float? FadeInDurationMs;

	private float? FadeOutDurationMs;

	private bool IsLoop;

	private bool HasFadeInTriggered;

	private bool IsFadingOut;

	private bool CloseAfterFadeOut;

	private int RequestId => (OpenParam as MusicSubtitleManager.IMusicSubtitleViewParam)?.RequestId ?? 0;

	private bool IsStoppedOrClosing
	{
		get
		{
			if (!IsStopped && ClosePromise == null && !WaitToDestroy && !IsDestroyByClear)
			{
				return IsDestroyOrDestroying;
			}
			return true;
		}
	}

	public MusicSubtitleView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
		AudioListener = new MusicSubtitleManager.MusicSubtitleViewListener
		{
			OnAudioReset = ResetSubtitle,
			OnAudioStart = (float position, string @event) =>
			{
				if (!IsStoppedOrClosing)
				{
					CurrentTime = position;
					IsPlaying = true;
					ResetAudioStartTimeByCurrentTime();
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("akEvent", @event);
					buffer[1] = ("StartTime", AudioStartTime);
					buffer[2] = ("StartPosition", position);
					instance.Info((ELogModule)115, (ELogAuthor)27, "[MusicSubtitle] 音乐字幕播放开始", (ReadOnlySpan<(string, object)>)buffer);
				}
			},
			OnAudioEnd = (string @event) =>
			{
				Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "[MusicSubtitle] 音乐字幕播放结束", new ReadOnlySpan<(string, object)>(("akEvent", (object)@event)));
				StopAndClose();
			}
		};
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		if (IsStoppedOrClosing)
		{
			return;
		}
		MusicSubtitleManager.IMusicSubtitleViewParam musicSubtitleViewParam = OpenParam as MusicSubtitleManager.IMusicSubtitleViewParam;
		FadeInDurationMs = musicSubtitleViewParam?.FadeInDurationMs;
		FadeOutDurationMs = musicSubtitleViewParam?.FadeOutDurationMs;
		IsLoop = musicSubtitleViewParam?.IsLoop ?? false;
		UiViewSequence.AddSequenceFinishEvent("Close01", OnFadeOutFinished);
		ResetSubtitle();
		string musicSubtitleGroupTag = MusicSubtitleManager.GetMusicSubtitleGroupTag(RequestId);
		if (string.IsNullOrEmpty(musicSubtitleGroupTag))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("id", musicSubtitleGroupTag);
			buffer[1] = ("RequestId", RequestId);
			instance.Error((ELogModule)115, (ELogAuthor)27, "[MusicSubtitle] 音乐字幕配置错误", (ReadOnlySpan<(string, object)>)buffer);
			StopAndClose();
			return;
		}
		IReadOnlyList<MusicSubTitle> musicSubtitle = MusicSubtitleConfig.Instance.GetMusicSubtitle(musicSubtitleGroupTag);
		if (musicSubtitle == null)
		{
			Log.Instance.Error((ELogModule)115, (ELogAuthor)27, "[MusicSubtitle] 找不到音乐字幕配置", new ReadOnlySpan<(string, object)>(("id", (object)musicSubtitleGroupTag)));
			StopAndClose();
			return;
		}
		foreach (MusicSubTitle item in musicSubtitle)
		{
			MusicSubTitle current = item;
			SubtitleConfigProxy subtitleConfigProxy = new SubtitleConfigProxy();
			subtitleConfigProxy.StartTime = current.AppearTime * 1000f;
			subtitleConfigProxy.EndTime = current.EndTime * 1000f;
			subtitleConfigProxy.OriginSubtitleId = PublicUtil.Instance.GetConfigIdByTable(ETableText.OriginSubtitle, current.Id);
			subtitleConfigProxy.TranslationSubtitleId = PublicUtil.Instance.GetConfigIdByTable(ETableText.TranslationSubtitle, current.Id);
			string configTextByKey = PublicUtil.Instance.GetConfigTextByKey(subtitleConfigProxy.OriginSubtitleId);
			subtitleConfigProxy.HideOrigin = configTextByKey.Contains("{KeepOrigin}");
			SubtitleConfigList.Add(subtitleConfigProxy);
		}
		SubtitleConfigList.Sort((SubtitleConfigProxy a, SubtitleConfigProxy b) => a.StartTime.CompareTo(b.StartTime));
	}

	protected override void OnAfterShow()
	{
		if (!IsStoppedOrClosing)
		{
			OnVideoViewShow();
			EventSystem.Instance.Add(EEventName.VideoViewShow, (Action)OnVideoViewShow);
			EventSystem.Instance.Add<bool>(EEventName.VideoViewHide, OnVideoViewHide);
			EventSystem.Instance.Add(EEventName.PlotSequenceStarted, (Action)ResetAudioStartTime);
			EventSystem.Instance.Add(EEventName.PlotSequenceEnd, (Action)SeekAudio);
			Application.Instance.AddApplicationHandler((EApplicationLifetimeDelegate)1, (Action)OnApplicationHasReactivated);
			Application.Instance.AddApplicationHandler((EApplicationLifetimeDelegate)0, (Action)OnApplicationWillDeactivate);
			ResetSubtitle();
			if (!MusicSubtitleManager.AttachView(RequestId, AudioListener))
			{
				StopAndClose();
			}
		}
	}

	private void ResetSubtitle()
	{
		if (!IsStoppedOrClosing)
		{
			IsPlaying = false;
			CurrentTime = 0f;
			TimeSinceLastCorrection = 0f;
			AudioStartTime = 0f;
			CurrentSubtitleProxy = null;
			UUIText? text = GetText(0);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			UUIText? text2 = GetText(1);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(false);
			}
		}
	}

	public void StopAndClose(float? fadeOutDurationMs = null)
	{
		StopAudio();
		if (ClosePromise == null && !WaitToDestroy && !IsDestroyByClear && !IsDestroyOrDestroying)
		{
			if (fadeOutDurationMs.HasValue)
			{
				FadeOutDurationMs = fadeOutDurationMs.Value;
			}
			if (IsFadingOut)
			{
				CloseAfterFadeOut = true;
			}
			else if (CurrentSubtitleProxy != null && CanFadeOut())
			{
				CloseAfterFadeOut = true;
				PlayFadeOut();
			}
			else
			{
				CloseMe();
			}
		}
	}

	private void StopAudio()
	{
		IsStopped = true;
		IsPlaying = false;
		MusicSubtitleManager.Stop(RequestId);
	}

	protected override void OnBeforeHide()
	{
	}

	protected override void OnAfterHide()
	{
		if (InVideo)
		{
			GetOriginalItem().SetUIParent(UiLayer.Instance.GetLayerRootUiItem(ELayerType.Float), false);
			InVideo = false;
		}
		EventSystem.Instance.Remove(EEventName.VideoViewShow, (Action)OnVideoViewShow);
		EventSystem.Instance.Remove<bool>(EEventName.VideoViewHide, OnVideoViewHide);
		EventSystem.Instance.Remove(EEventName.PlotSequenceStarted, (Action)ResetAudioStartTime);
		EventSystem.Instance.Remove(EEventName.PlotSequenceEnd, (Action)SeekAudio);
		Application.Instance.RemoveApplicationHandler((EApplicationLifetimeDelegate)1, (Action)OnApplicationHasReactivated);
		Application.Instance.RemoveApplicationHandler((EApplicationLifetimeDelegate)0, (Action)OnApplicationWillDeactivate);
		IsPlaying = false;
		MusicSubtitleManager.DetachView(RequestId, AudioListener);
	}

	protected override void OnBeforeDestroy()
	{
	}

	private void OnVideoViewShow()
	{
		UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.VideoView);
		if (!InVideo && viewByName != null)
		{
			UUIItem rootItem = viewByName.GetRootItem();
			GetOriginalItem().SetUIParent(rootItem, false);
			InVideo = true;
		}
	}

	private void OnVideoViewHide(bool isPlayToEnd)
	{
		if (InVideo)
		{
			GetOriginalItem().SetUIParent(UiLayer.Instance.GetLayerRootUiItem(ELayerType.Float), false);
			InVideo = false;
		}
		if (!isPlayToEnd)
		{
			StopAndClose();
		}
	}

	private void OnApplicationHasReactivated()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		TimerSystem.Instance.Next((TTimerAction)((float _) =>
		{
			Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "[MusicSubtitle] 应用重新激活", default(ReadOnlySpan<(string, object)>));
			if (!InVideo)
			{
				SeekAudio();
			}
		}), (Stat)null, (string)null);
	}

	private void OnApplicationWillDeactivate()
	{
		Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "[MusicSubtitle] 应用将暂停", default(ReadOnlySpan<(string, object)>));
		if (!InVideo)
		{
			ResetAudioStartTime();
		}
	}

	protected override void OnTick(float deltaTime)
	{
		if (!IsPlaying || IsStoppedOrClosing)
		{
			return;
		}
		CurrentTime += deltaTime;
		TimeSinceLastCorrection += deltaTime;
		if (TimeSinceLastCorrection > 1000f || deltaTime > 100f)
		{
			TimeSinceLastCorrection = 0f;
			SyncAudioTimeToSubtitle();
		}
		UUIText text = GetText(0);
		UUIText text2 = GetText(1);
		SubtitleConfigProxy subtitleInRange = GetSubtitleInRange(CurrentTime);
		if (CurrentSubtitleProxy != subtitleInRange && subtitleInRange != null)
		{
			CurrentSubtitleProxy = subtitleInRange;
			TryPlayFadeIn();
			((UUIItem)text2).SetUIActive(true);
			text2.ShowTextNew(subtitleInRange.TranslationSubtitleId);
			if (subtitleInRange.HideOrigin)
			{
				((UUIItem)text).SetUIActive(false);
			}
			else
			{
				((UUIItem)text).SetUIActive(true);
				text.ShowTextNew(subtitleInRange.OriginSubtitleId);
			}
		}
		if (subtitleInRange == null && CurrentSubtitleProxy != null)
		{
			if (CurrentSubtitleProxy == SubtitleConfigList[SubtitleConfigList.Count - 1] && !IsLoop && CanFadeOut())
			{
				PlayFadeOut();
			}
			else
			{
				((UUIItem)text).SetUIActive(false);
				((UUIItem)text2).SetUIActive(false);
			}
			CurrentSubtitleProxy = null;
		}
	}

	private SubtitleConfigProxy? GetSubtitleInRange(float time)
	{
		foreach (SubtitleConfigProxy subtitleConfig in SubtitleConfigList)
		{
			if (time >= subtitleConfig.StartTime && time < subtitleConfig.EndTime)
			{
				return subtitleConfig;
			}
		}
		return null;
	}

	private void SyncAudioTimeToSubtitle()
	{
		if (IsPlaying && !IsStoppedOrClosing)
		{
			int? sourcePlayPosition = MusicSubtitleManager.GetSourcePlayPosition(RequestId);
			if (sourcePlayPosition.HasValue)
			{
				CurrentTime = sourcePlayPosition.Value;
			}
		}
	}

	public void SeekAudio()
	{
		if (IsPlaying && !IsStoppedOrClosing && !SequenceModel.Instance.IsPlaying)
		{
			float num = SequenceModel.Instance.GetCurrentPlayPosition() * 1000f - AudioStartTime;
			if (!MathUtils.Instance.IsNearlyEqual((double)num, (double)CurrentTime, (double?)40.0))
			{
				CurrentTime = num;
				MusicSubtitleManager.Seek(RequestId, (int)CurrentTime);
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("CurrentTime", CurrentTime);
				buffer[1] = ("AudioStartTime", AudioStartTime);
				instance.Info((ELogModule)115, (ELogAuthor)27, "[MusicSubtitleSync] 同步音频时间", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	public void ResetAudioStartTime()
	{
		if (IsPlaying && !IsStoppedOrClosing && SequenceModel.Instance.IsPlaying)
		{
			SyncAudioTimeToSubtitle();
			ResetAudioStartTimeByCurrentTime();
		}
	}

	private void ResetAudioStartTimeByCurrentTime()
	{
		if (SequenceModel.Instance.IsPlaying)
		{
			AudioStartTime = SequenceModel.Instance.GetCurrentPlayPosition() * 1000f - CurrentTime;
			Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "[MusicSubtitleSync] 重置音频开始时间", new ReadOnlySpan<(string, object)>(("AudioStartTime", (object)AudioStartTime)));
		}
	}

	private void TryPlayFadeIn()
	{
		if (HasFadeInTriggered || !FadeInDurationMs.HasValue || FadeInDurationMs.Value <= 0f)
		{
			return;
		}
		HasFadeInTriggered = true;
		if (!LevelSequencePlayer.GetBanned())
		{
			UiViewSequence.PlaySequencePurely("Start01");
			if (!TrySetPlayDuration("Start01", FadeInDurationMs.Value))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Sequence", "Start01");
				buffer[1] = ("FadeInDurationMs", FadeInDurationMs);
				instance.Error((ELogModule)115, (ELogAuthor)119, "[MusicSubtitle] 淡入动画未配置或未绑定，淡入退化为无", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	private bool CanFadeOut()
	{
		if (FadeOutDurationMs.HasValue && FadeOutDurationMs.Value > 0f)
		{
			return !LevelSequencePlayer.GetBanned();
		}
		return false;
	}

	private void PlayFadeOut()
	{
		IsFadingOut = true;
		if (UiViewSequence.HasSequenceNameInPlaying("Start01"))
		{
			UiViewSequence.StopSequenceByKey("Start01");
		}
		UiViewSequence.PlaySequencePurely("Close01");
		if (!TrySetPlayDuration("Close01", FadeOutDurationMs.Value))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Sequence", "Close01");
			buffer[1] = ("FadeOutDurationMs", FadeOutDurationMs);
			instance.Error((ELogModule)115, (ELogAuthor)119, "[MusicSubtitle] 淡出动画未配置或未绑定，淡出退化为无", (ReadOnlySpan<(string, object)>)buffer);
			OnFadeOutFinished("Close01");
		}
	}

	private void OnFadeOutFinished(string sequenceName)
	{
		if (IsFadingOut)
		{
			IsFadingOut = false;
			UUIText? text = GetText(0);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			UUIText? text2 = GetText(1);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(false);
			}
			if (CloseAfterFadeOut)
			{
				CloseAfterFadeOut = false;
				CloseMe();
			}
		}
	}

	private bool TrySetPlayDuration(string sequenceName, float durationMs)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (durationMs <= 0f)
		{
			return false;
		}
		AActor? rootActor = GetRootActor();
		AActor? obj = ((rootActor is AUIBaseActor) ? rootActor : null);
		object obj2;
		if (obj == null)
		{
			obj2 = null;
		}
		else
		{
			ALevelSequenceActor sequencePlayerByKey = ((AUIBaseActor)obj).GetSequencePlayerByKey(sequenceName);
			obj2 = ((sequencePlayerByKey != null) ? sequencePlayerByKey.SequencePlayer : null);
		}
		ULevelSequencePlayer val = (ULevelSequencePlayer)obj2;
		if (val == null)
		{
			return false;
		}
		FQualifiedFrameTime duration = ((UMovieSceneSequencePlayer)val).GetDuration();
		float num = ((float)duration.Time.FrameNumber.Value + duration.Time.SubFrame) * (float)duration.Rate.Denominator / (float)duration.Rate.Numerator;
		if (num <= 0f)
		{
			return false;
		}
		((UMovieSceneSequencePlayer)val).SetPlayRate(num * 1000f / durationMs);
		return true;
	}
}
