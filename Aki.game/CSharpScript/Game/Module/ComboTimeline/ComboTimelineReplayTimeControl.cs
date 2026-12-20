using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Module.ComboTimeline;

public class ComboTimelineReplayTimeControl
{
	private bool IsEnabled;

	private float PlaybackRate = 1f;

	private float? OriginalPlaybackRate;

	private float? OriginalNetworkGlobalTimeDilation;

	public void SetPlaybackRate(float playbackRate)
	{
		if (!OriginalPlaybackRate.HasValue)
		{
			OriginalPlaybackRate = UGameplayStatics.GetGlobalTimeDilation((UObject)(object)GlobalData.World) / CharacterModel.Instance.SelfCenteredTimeDilation;
			OriginalNetworkGlobalTimeDilation = GameModeController.Instance.NetworkGlobalTimeDilation;
			EventSystem.Instance.Add<ESelfCenteredMode, float>(EEventName.OnSwitchSelfCenteredMode, OnSwitchSelfCenteredMode);
		}
		PlaybackRate = playbackRate;
		ApplyPlaybackRate();
		GameModeController.Instance.SetNetworkGlobalTimeDilation(playbackRate);
	}

	public void ResetPlaybackRate()
	{
		if (OriginalPlaybackRate.HasValue)
		{
			EventSystem.Instance.Remove<ESelfCenteredMode, float>(EEventName.OnSwitchSelfCenteredMode, OnSwitchSelfCenteredMode);
			UGameplayStatics.SetGlobalTimeDilation((UObject)(object)GlobalData.World, CharacterModel.Instance.SelfCenteredTimeDilation * OriginalPlaybackRate.Value);
			GameModeController.Instance.SetNetworkGlobalTimeDilation(OriginalNetworkGlobalTimeDilation);
			OriginalPlaybackRate = null;
			OriginalNetworkGlobalTimeDilation = null;
			PlaybackRate = 1f;
		}
	}

	public void Reset()
	{
		ResetPlaybackRate();
		Disable();
	}

	private void OnSwitchSelfCenteredMode(ESelfCenteredMode mode, float timeDilation)
	{
		ApplyPlaybackRate();
	}

	private void ApplyPlaybackRate()
	{
		UGameplayStatics.SetGlobalTimeDilation((UObject)(object)GlobalData.World, CharacterModel.Instance.SelfCenteredTimeDilation * PlaybackRate);
	}

	public void Enable()
	{
		if (!IsEnabled)
		{
			IsEnabled = true;
			EventSystem.Instance.Add(EEventName.TriggerUiTimeDilation, (Action)RefreshCameraTimeDilation);
			EventSystem.Instance.Add<bool>(EEventName.OnSetGamePaused, OnGamePaused);
			GameModeController.Instance.SetTimeDilation(0f, ETimeDilationType.ComboTimelinePause);
		}
	}

	public void Disable()
	{
		if (IsEnabled)
		{
			IsEnabled = false;
			EventSystem.Instance.Remove(EEventName.TriggerUiTimeDilation, (Action)RefreshCameraTimeDilation);
			EventSystem.Instance.Remove<bool>(EEventName.OnSetGamePaused, OnGamePaused);
			GameModeController.Instance.SetTimeDilation(1f, ETimeDilationType.ComboTimelinePause);
		}
	}

	private void OnGamePaused(bool paused)
	{
		RefreshCameraTimeDilation();
	}

	private void RefreshCameraTimeDilation()
	{
		GameModeModel instance = GameModeModel.Instance;
		if (!IsEnabled || instance.ForceDisableGamePaused)
		{
			return;
		}
		float num = 1f;
		foreach (KeyValuePair<ETimeDilationType, float> item in instance.TimeDilationMap)
		{
			if (item.Key != ETimeDilationType.ComboTimelinePause)
			{
				num *= item.Value;
			}
		}
		if (TickSystem.Instance.IsSetPaused || (double)num < 1E-08)
		{
			num = 0f;
		}
		CameraController.Instance.SetTimeDilation(num);
	}
}
