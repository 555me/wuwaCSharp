using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.Guarantee;

public class GuaranteeStopLevelPlayRoleMontageParams : ActionParams
{
	public int SessionId { get; set; }

	public int EntityId { get; set; }
}
