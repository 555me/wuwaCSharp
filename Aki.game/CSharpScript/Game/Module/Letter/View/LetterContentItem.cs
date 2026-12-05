using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Plot.PlotView.PlotComponent;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Letter.View;

public class LetterContentItem : GridProxyAbstract<ITalkItem>
{
	private class EComponent
	{
		public const int TxtLetterContent = 0;
	}

	private PlotTextWriterComponent? WriterComp;

	private PlotTextAudioComponent? AudioComp;

	private TimerHandle? EndTimer;

	private long ProtectEndMs;

	private float TypingDurationSec;

	private int BoundTalkId = -1;

	private bool IsPlaying;

	private bool HasFiredFinished;

	private Action? OnFinishedCallback;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(ITalkItem data, bool isSelected, int gridIndex)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		if (BoundTalkId == data.Id)
		{
			return;
		}
		BoundTalkId = data.Id;
		IsPlaying = false;
		HasFiredFinished = false;
		OnFinishedCallback = null;
		ClearRuntime();
		UUIText text = GetText(0);
		if (text == null)
		{
			return;
		}
		if (!string.IsNullOrEmpty(data.TidTalk))
		{
			LguiUtil.Instance.SetLocalTextNew(text, data.TidTalk);
		}
		else
		{
			text.SetText("", true);
		}
		ITalkItem obj = ((data is ITalkItemDialog) ? data : null);
		float alpha;
		if (obj != null)
		{
			ITalkItemStyle style = ((ITalkItemDialog)obj).Style;
			if (((style != null) ? new Nullable(style.Type) : ((Nullable)null)) == (Nullable)0)
			{
				alpha = 0.67f;
				goto IL_00c6;
			}
		}
		alpha = 1f;
		goto IL_00c6;
		IL_00c6:
		((UUIItem)text).SetAlpha(alpha);
		AActor owner = ((UActorComponent)text).GetOwner();
		UActorComponent obj2 = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIEffectTextAnimation.StaticClass())) : null);
		UUIEffectTextAnimation val = (UUIEffectTextAnimation)(object)((obj2 is UUIEffectTextAnimation) ? obj2 : null);
		UActorComponent obj3 = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass())) : null);
		ULGUIPlayTweenComponent val2 = (ULGUIPlayTweenComponent)(object)((obj3 is ULGUIPlayTweenComponent) ? obj3 : null);
		if (val == null || val2 == null)
		{
			Log.Instance.Warn((ELogModule)112, (ELogAuthor)7, "[LetterContentItem] 文本打字机组件缺失", new ReadOnlySpan<(string, object)>(("TalkId", (object)data.Id)));
			return;
		}
		WriterComp = new PlotTextWriterComponent();
		WriterComp.Init(new PlotTextWriterComponentContext
		{
			TextComponent = text,
			TextAnimComp = val,
			TweenComp = val2
		});
		TypingDurationSec = PlotComponentUtils.GetTextWriterAnimDuration(data, text, PlotComponentUtils.GetTextWriterAnimSpeed(bIsInteraction: false));
		WriterComp.SetPlayDuration(TypingDurationSec);
		AudioComp = new PlotTextAudioComponent();
		AudioComp.Init(new PlotTextAudioComponentContext
		{
			OnAudioStartDelegate = OnAudioStart
		});
		AudioComp.TryPlayTalkAudioByTalkItem(data);
		ProtectEndMs = DateTimeOffset.Now.ToUnixTimeMilliseconds() + (long)PlotComponentUtils.GetTalkWaitTime(data);
		IsPlaying = true;
		WriterComp.Play();
		ScheduleEndTimer(TypingDurationSec);
	}

	public void ForceComplete()
	{
		if (IsPlaying)
		{
			WriterComp?.JumpToEnd();
			AudioComp?.StopAudio();
			ClearEndTimer();
			ProtectEndMs = 0L;
			IsPlaying = false;
			FireFinished();
		}
	}

	public bool IsInProtectTime()
	{
		return DateTimeOffset.Now.ToUnixTimeMilliseconds() < ProtectEndMs;
	}

	public long GetProtectRemainingMs()
	{
		return Math.Max(0L, ProtectEndMs - DateTimeOffset.Now.ToUnixTimeMilliseconds());
	}

	public bool IsFinished()
	{
		return HasFiredFinished;
	}

	public void SetOnFinished(Action callback)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("TalkId", BoundTalkId);
		buffer[1] = ("HasFiredFinished", HasFiredFinished);
		instance.Info((ELogModule)112, (ELogAuthor)7, "[WL-Finish] ContentItem.SetOnFinished", (ReadOnlySpan<(string, object)>)buffer);
		if (HasFiredFinished)
		{
			callback();
		}
		else
		{
			OnFinishedCallback = callback;
		}
	}

	public override object GetKey(ITalkItem data, int displayIndex)
	{
		return data.Id;
	}

	protected override void OnBeforeDestroy()
	{
		ClearRuntime();
	}

	private void OnAudioStart()
	{
		float val = (AudioComp?.GetAudioDuration() ?? 0f) / 1000f;
		ScheduleEndTimer(Math.Max(TypingDurationSec, val));
	}

	private void ScheduleEndTimer(float durationSeconds)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		ClearEndTimer();
		int num = Math.Max(0, (int)Math.Floor(durationSeconds * 1000f));
		if (num <= 0)
		{
			IsPlaying = false;
			FireFinished();
			return;
		}
		EndTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			EndTimer = null;
			IsPlaying = false;
			FireFinished();
		}), (float)num, (Stat)null, (string)null, true, 1f);
	}

	private void FireFinished()
	{
		if (!HasFiredFinished)
		{
			HasFiredFinished = true;
			Action? onFinishedCallback = OnFinishedCallback;
			OnFinishedCallback = null;
			onFinishedCallback?.Invoke();
		}
	}

	private void ClearEndTimer()
	{
		if (EndTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(EndTimer);
			EndTimer = null;
		}
	}

	private void ClearRuntime()
	{
		ClearEndTimer();
		WriterComp?.Clear();
		WriterComp = null;
		AudioComp?.StopAudio();
		AudioComp = null;
	}
}
