using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.Guarantee;

public class GuaranteeStopEffectParams : ActionParams, IGuaranteeStopEffectParams
{
	public int? EffectId { get; set; }

	public int? ScreenEffectHandle { get; set; }

	public string? Mp4Name { get; set; }
}
