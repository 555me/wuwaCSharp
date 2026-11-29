using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents.OpenSystem;

public class OpenSystemGravityFlip : OpenSystemBase
{
	public OpenSystemGravityFlip(LevelEventOpenSystem eventBase)
		: base(eventBase)
	{
	}

	public override EUiViewName? GetViewName(OpenSystemBoard? inParams = null, GeneralContext? context = null)
	{
		return EUiViewName.GravityFlipView;
	}
}
