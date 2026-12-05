using Aki.Protocol;

namespace CSharpScript.Game.Module.TowerDefence;

public class TowerDefenseParsedStageMessage : ITowerDefenseParsedStageMessage
{
	public TowerDefenceInstanceInfo Meta { get; set; }

	public int Id { get; set; }

	public long UnlockTime { get; set; }

	public bool Passed { get; set; }

	public double PassTime { get; set; }

	public bool Rewarded { get; set; }

	public int Record { get; set; }

	public bool RecordOverThreshold { get; set; }
}
