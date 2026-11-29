using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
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

	private int AudioHandle;

	private float CurrentTime;

	private SubtitleConfigProxy? CurrentSubtitleProxy;

	private float TimeSinceLastCorrection;

	private bool IsPlaying;

	private bool IsLoop;

	private bool IsStopped;

	private string? AkEvent;

	private float AudioStartTime = -1f;

	private bool InVideo;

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
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		if (IsStoppedOrClosing)
		{
			return;
		}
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
		object? openParam = OpenParam;
		IPostAkEventMusicSubtitle val = (IPostAkEventMusicSubtitle)((openParam is IPostAkEventMusicSubtitle) ? openParam : null);
		string musicSubtitleGroupTag = val.MusicSubtitleGroupTag;
		AkEvent = AudioSystem.Instance.parseAudioEventPath(val.AkEvent);
		IsLoop = val.IsLoop == true;
		if (string.IsNullOrEmpty(musicSubtitleGroupTag) || string.IsNullOrEmpty(AkEvent))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("id", musicSubtitleGroupTag);
			buffer[1] = ("akEvent", AkEvent);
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
			if (AudioHandle != 0)
			{
				IsPlaying = true;
				SyncAudioTimeToSubtitle();
				ResetAudioStartTimeByCurrentTime();
			}
			else
			{
				PlayAudio();
			}
		}
	}

	private void PlayAudio()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		if (IsStoppedOrClosing || AudioHandle != 0)
		{
			return;
		}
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
		AudioHandle = AudioSystem.Instance.PostEvent(AkEvent, (AActor)null, (Nullable)new PostEventArgs
		{
			CallbackHandler = (EAkCallbackType callbackType, UAkCallbackInfo? _) =>
			{
				//IL_0009: Unknown result type (might be due to invalid IL or missing references)
				//IL_0065: Unknown result type (might be due to invalid IL or missing references)
				//IL_0067: Invalid comparison between Unknown and I4
				if (!IsStoppedOrClosing)
				{
					if ((int)callbackType == 0)
					{
						if (AudioHandle != 0)
						{
							AudioHandle = 0;
							IsPlaying = false;
							Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "[MusicSubtitle] 音乐字幕播放结束", new ReadOnlySpan<(string, object)>(("akEvent", (object)AkEvent)));
							if (IsLoop)
							{
								PlayAudio();
							}
							else
							{
								StopAndClose();
							}
						}
					}
					else if ((int)callbackType == 3 && !IsPlaying)
					{
						IsPlaying = true;
						SyncAudioTimeToSubtitle();
						ResetAudioStartTimeByCurrentTime();
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer = default;
						buffer[0] = ("akEvent", AkEvent);
						buffer[1] = ("StartTime", AudioStartTime);
						buffer[2] = ("StartPosition", CurrentTime);
						instance.Info((ELogModule)115, (ELogAuthor)27, "[MusicSubtitle] 音乐字幕播放开始", (ReadOnlySpan<(string, object)>)buffer);
					}
				}
			},
			CallbackMask = (ECallbackMask)9
		});
		if (AudioHandle == 0)
		{
			Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "[MusicSubtitle] 音乐字幕播放失败", new ReadOnlySpan<(string, object)>(("akEvent", (object)AkEvent)));
			StopAndClose();
		}
		else
		{
			Log.Instance.Info((ELogModule)34, (ELogAuthor)57, "[MusicSubtitle][Game.Action] PostEvent", new ReadOnlySpan<(string, object)>(("Event", (object)AkEvent)));
		}
	}

	public void StopAndClose()
	{
		StopAudio();
		if (ClosePromise == null && !WaitToDestroy && !IsDestroyByClear && !IsDestroyOrDestroying)
		{
			CloseMe();
		}
	}

	private void StopAudio()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		IsStopped = true;
		IsPlaying = false;
		int audioHandle = AudioHandle;
		AudioHandle = 0;
		if (audioHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(audioHandle, (EAudioActionType)0, (Nullable)new ExecuteActionArgs
			{
				TransitionDuration = 0
			});
		}
	}

	protected override void OnBeforeHide()
	{
		if (IsStoppedOrClosing || LastHide)
		{
			StopAudio();
		}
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
	}

	protected override void OnBeforeDestroy()
	{
		StopAudio();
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
			((UUIItem)text).SetUIActive(false);
			((UUIItem)text2).SetUIActive(false);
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
			int? sourcePlayPosition = AudioSystem.Instance.GetSourcePlayPosition(AudioHandle, false);
			if (sourcePlayPosition.HasValue)
			{
				CurrentTime = sourcePlayPosition.Value;
			}
		}
	}

	public void SeekAudio()
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		if (IsPlaying && !IsStoppedOrClosing && !SequenceModel.Instance.IsPlaying)
		{
			float num = SequenceModel.Instance.GetCurrentPlayPosition() * 1000f - AudioStartTime;
			if (!MathUtils.Instance.IsNearlyEqual((double)num, (double)CurrentTime, (double?)40.0))
			{
				CurrentTime = num;
				AudioSystem.Instance.SeekOnEvent(AkEvent, (int)CurrentTime, (Nullable)new SeekOnEventArgs((AActor)null, (int?)AudioHandle, (bool?)null));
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
}
