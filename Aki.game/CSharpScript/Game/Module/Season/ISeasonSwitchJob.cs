using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Season;

public interface ISeasonSwitchJob
{
	ESeason TargetSeason { get; set; }

	double TargetValue { get; set; }

	double Speed { get; set; }

	double RemainDistance { get; set; }

	TSeasonSwitchCallback? OnComplete { get; set; }
}
