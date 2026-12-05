using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Audio;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionSetAudioState : FlowActionBase
{
	protected override void OnExecute()
	{
		ActionParams val = ActionInfo.Params;
		SetAudioState val2 = (SetAudioState)(object)((val is SetAudioState) ? val : null);
		if (val2 != null)
		{
			GameAudioController.Instance.UpdateAudioStatebyClient(val2.AudioConfig);
		}
	}

	protected override void OnBackgroundExecute()
	{
		OnExecute();
	}
}
