using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.GenericPrompt.View;

public class TeachingTipsPanel : UiPanelBase
{
	private const int NAME_TEXT = 0;

	private TimerHandle? DisplayTimer;

	private int DisplayVersion;

	private LevelSequencePlayer? TipsSequence;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIText)) };
	}

	protected override void OnStart()
	{
		TipsSequence = new LevelSequencePlayer(GetRootItem());
	}

	public void Show(string textId, int durationMs, Action? onFinished = null, params object[] textParams)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected Obj, but got Unknown
		Cancel();
		SetText(textId, textParams);
		SetUiActive(visibility: true);
		int version = DisplayVersion;
		if (durationMs <= 0)
		{
			Finish(version, onFinished);
			return;
		}
		PlayStartSequence(durationMs);
		DisplayTimer = TimerSystem.RealTimeInstance.Delay((TTimerAction)((float _) =>
		{
			Finish(version, onFinished);
		}), (float)durationMs, (Stat)null, "TeachingTips", true, 1f);
		if (DisplayTimer == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("TextId", textId);
			buffer[1] = ("DurationMs", durationMs);
			instance.Error((ELogModule)102, (ELogAuthor)96, "[TeachingTips] 提示计时器创建失败，跳过本次提示", (ReadOnlySpan<(string, object)>)buffer);
			Finish(version, onFinished);
		}
	}

	private void PlayStartSequence(int durationMs)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		TipsSequence.PlayLevelSequenceByName("Start", blockClick: false, 1f);
		AActor? rootActor = GetRootActor();
		AActor? obj = ((rootActor is AUIBaseActor) ? rootActor : null);
		object obj2;
		if (obj == null)
		{
			obj2 = null;
		}
		else
		{
			ALevelSequenceActor sequencePlayerByKey = ((AUIBaseActor)obj).GetSequencePlayerByKey("Start");
			obj2 = ((sequencePlayerByKey != null) ? sequencePlayerByKey.SequencePlayer : null);
		}
		ULevelSequencePlayer val = (ULevelSequencePlayer)obj2;
		if (val != null)
		{
			FQualifiedFrameTime duration = ((UMovieSceneSequencePlayer)val).GetDuration();
			float num = ((float)duration.Time.FrameNumber.Value + duration.Time.SubFrame) * (float)duration.Rate.Denominator / (float)duration.Rate.Numerator;
			((UMovieSceneSequencePlayer)val).SetPlayRate(num * 1000f / (float)durationMs);
		}
	}

	public void SetText(string textId, params object[] textParams)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), textId, textParams);
	}

	public void Cancel()
	{
		DisplayVersion++;
		TimerHandle? displayTimer = DisplayTimer;
		if (displayTimer != null)
		{
			displayTimer.Remove();
		}
		DisplayTimer = null;
		TipsSequence?.StopSequenceByKey("Start");
		SetUiActive(visibility: false);
	}

	protected override void OnBeforeDestroy()
	{
		Cancel();
		TipsSequence?.Clear();
		TipsSequence = null;
	}

	private void Finish(int version, Action? onFinished)
	{
		if (version == DisplayVersion)
		{
			DisplayTimer = null;
			DisplayVersion++;
			TipsSequence?.StopSequenceByKey("Start", needEvent: false, toLastFrame: true);
			SetUiActive(visibility: false);
			onFinished?.Invoke();
		}
	}
}
