using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents.OpenSystem;

public class OpenSystemContributionLevel : OpenSystemBase
{
	public OpenSystemContributionLevel(LevelEventOpenSystem eventBase)
		: base(eventBase)
	{
	}

	public override EUiViewName? GetViewName(OpenSystemBoard? inParams = null, GeneralContext? context = null)
	{
		return EUiViewName.RegionalQuestView;
	}
}
