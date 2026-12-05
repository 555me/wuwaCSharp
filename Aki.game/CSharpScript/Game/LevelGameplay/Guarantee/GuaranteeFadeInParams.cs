using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.Guarantee;

public class GuaranteeFadeInParams : ActionParams, IGuaranteeFadeInParams
{
	public bool? KeepFadeAfterTreeRollBack { get; set; }
}
