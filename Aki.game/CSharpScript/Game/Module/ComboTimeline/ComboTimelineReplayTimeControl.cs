using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Module.ComboTimeline;

public class ComboTimelineReplayTimeControl
{
	private const string PAUSE_REASON = "ComboTimelinePause";

	private bool IsPausedByReplay;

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
		if (!IsPausedByReplay)
		{
			IsPausedByReplay = true;
			GameModeController.Instance.SetGamePaused(bPaused: true, "ComboTimelinePause");
		}
	}

	public void Disable()
	{
		if (IsPausedByReplay)
		{
			IsPausedByReplay = false;
			GameModeController.Instance.SetGamePaused(bPaused: false, "ComboTimelinePause");
		}
	}
}
