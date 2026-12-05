public interface IExtraDamageResult
{
	float HardnessResult { get; set; }

	float RageResult { get; set; }

	bool HitWeakness { get; set; }

	bool PartDestroyed { get; set; }

	float EnergyResult { get; set; }

	long CounterSkillId { get; set; }
}
