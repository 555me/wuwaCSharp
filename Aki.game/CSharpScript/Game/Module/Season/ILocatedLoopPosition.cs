using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Season;

internal interface ILocatedLoopPosition
{
	ESeason Season { get; set; }

	ESeasonLoopPhase Phase { get; set; }
}
