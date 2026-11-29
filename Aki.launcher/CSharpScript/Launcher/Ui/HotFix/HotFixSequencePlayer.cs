using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Launcher.Ui.HotFix;

public class HotFixSequencePlayer
{
	private AUIBaseActor? UiBaseActor;

	private UUIItem? UiItem;

	private readonly Dictionary<string, USequencePlayContext> PlayContextMap = new Dictionary<string, USequencePlayContext>();

	public HotFixSequencePlayer(UUIItem uiItem)
	{
		UiItem = uiItem;
		AActor owner = ((UActorComponent)uiItem).GetOwner();
		UiBaseActor = (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null);
	}

	private USequencePlayContext? GetSequencePlayContext(string sequenceName)
	{
		if (!PlayContextMap.TryGetValue(sequenceName, out USequencePlayContext value))
		{
			value = UiBaseActor.GetSequencePlayContextOfKey(sequenceName);
			if (value == null)
			{
				return null;
			}
			value.bIsAsync = false;
			PlayContextMap[sequenceName] = value;
		}
		return value;
	}

	public bool PlaySequence(string sequenceName, Action? finishCallback = null)
	{
		USequencePlayContext playContext = GetSequencePlayContext(sequenceName);
		if (playContext == null)
		{
			LauncherLog.Instance.Warn("关卡序列不存在", default(ReadOnlySpan<(string, object)>));
			finishCallback?.Invoke();
			return false;
		}
		playContext.OnFinish.Bind((Action)(() =>
		{
			((FScriptDelegate)playContext.OnFinish).Unbind();
			finishCallback?.Invoke();
		}));
		playContext.ExecutePlay();
		LauncherLog.Instance.Info("播放关卡序列", ("SequenceName", (object)sequenceName));
		return true;
	}

	public bool StopSequence(string sequenceName, bool toLastFrame = false, Action? stopCallback = null)
	{
		if ((UnrealScriptStructProxy)(object)UiItem.LevelSequences.GetValueOrDefault(sequenceName) == (UnrealScriptStructProxy)null)
		{
			return false;
		}
		ALevelSequenceActor sequencePlayerByKey = UiBaseActor.GetSequencePlayerByKey(sequenceName);
		if (sequencePlayerByKey == null)
		{
			return false;
		}
		if (!PlayContextMap.TryGetValue(sequenceName, out USequencePlayContext value))
		{
			return false;
		}
		if (toLastFrame)
		{
			AUIBaseActor? uiBaseActor = UiBaseActor;
			FFrameTime time = ((UMovieSceneSequencePlayer)sequencePlayerByKey.SequencePlayer).GetDuration().Time;
			uiBaseActor.SequenceJumpToSecondByKey(sequenceName, ref time);
		}
		value.TryStop();
		stopCallback?.Invoke();
		return true;
	}

	public void ClearSequence()
	{
		PlayContextMap.Clear();
		UiBaseActor.ClearAllSequence();
		UiBaseActor = null;
		UiItem = null;
	}
}
