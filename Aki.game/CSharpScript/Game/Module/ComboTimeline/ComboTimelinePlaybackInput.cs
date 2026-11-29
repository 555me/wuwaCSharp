using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.ComboTimeline;

public class ComboTimelinePlaybackInput
{
	private bool IsEnabled;

	public void Enable()
	{
		if (!IsEnabled)
		{
			IsEnabled = true;
			InputDistributeController.Instance.BindActions(ComboTimelineDefine.playbackActionNames, OnPlaybackAction);
		}
	}

	public void Disable()
	{
		if (IsEnabled)
		{
			IsEnabled = false;
			InputDistributeController.Instance.UnBindActions(ComboTimelineDefine.playbackActionNames, OnPlaybackAction);
		}
	}

	private void OnPlaybackAction(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		if (IsEnabled && actionType == InputDistributeDefine.EActionType.Press)
		{
			ExecuteAction(actionName);
		}
	}

	public static void ExecuteAction(string actionName)
	{
		switch (actionName)
		{
		case "开启和停止倍速":
			ComboTimelineReplayController.ToggleFastForward();
			break;
		case "重新播放":
			ComboTimelineReplayController.RequestRestartReplay();
			break;
		case "演示播放和暂停":
			ComboTimelineReplayController.TogglePause();
			break;
		case "演示跳过":
			ComboTimelineReplayController.RequestSkip();
			break;
		}
	}
}
