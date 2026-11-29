using Aki.Protocol;

namespace CSharpScript.Game.Module.TowerDefence;

public interface ITowerDefenseParsedStageMessage
{
	TowerDefenceInstanceInfo Meta { get; set; }

	int Id { get; set; }

	long UnlockTime { get; set; }

	bool Passed { get; set; }

	double PassTime { get; set; }

	bool Rewarded { get; set; }

	int Record { get; set; }

	bool RecordOverThreshold { get; set; }
}
