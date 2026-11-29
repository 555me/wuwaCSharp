using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Plot;

public class PlotReviewTalkItemData
{
	public ITalkItem TalkItem { get; set; } = new ITalkItem();

	public bool IsPlaying { get; set; }

	public bool ShowSpeakerName { get; set; } = true;

	public PlotReviewTalkItemData()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
	}
}
