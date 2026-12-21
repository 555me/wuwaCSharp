using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Plot.Flow;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionPlayMovie : FlowActionBase
{
	protected override void OnExecute()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		ActionParams val = ActionInfo.Params;
		PlayMovie val2 = (PlayMovie)(object)((val is PlayMovie) ? val : null);
		ActionInfo? nextAction = FlowController.Instance.GetNextAction();
		bool value = nextAction != null && (int)nextAction.Name == 57;
		VideoLauncher.ShowVideoCg((val2 != null) ? val2.VideoName : null, () =>
		{
			VideoLauncher.SetupFrameEvent(null);
			FlowController.Instance.EnableSkip(enable: false);
			FinishExecute(isSuccess: true);
		}, new ShowVideoCgConfig
		{
			BackgroundFade = val2.BackgroundFade,
			RemainViewWhenEnd = value,
			InPlot = true,
			ProgramSpecialConfig = val2.ProgramSpecialConfig,
			ProgramSpecialConfigs = val2.ProgramSpecialConfigs,
			Mp4FadeOutTime = val2.Mp4FadeOutTime,
			Mp4FadeInTime = val2.Mp4FadeInTime,
			BlackBorderFadeOutTime = val2.BlackBorderFadeOutTime,
			Mp4BlendAnim = val2.Mp4BlendAnim,
			EndFadeInScreen = val2.EndFadeInScreen,
			SeamlessEndOnTick = (Context?.SeamlessPlot ?? false)
		});
		VideoLauncher.SetupFrameEvent(val2.Mp4FrameEvents);
	}

	protected override void OnInterruptExecute()
	{
		VideoLauncher.CloseVideoCg();
		VideoLauncher.SetupFrameEvent(null);
		FinishExecute(isSuccess: true);
	}
}
