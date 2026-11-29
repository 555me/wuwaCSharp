using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Season;

public interface ISeasonLoopState
{
	ESeason CurrentSeason { get; set; }

	ESeasonLoopPhase Phase { get; set; }

	double PhaseElapsed { get; set; }
}
