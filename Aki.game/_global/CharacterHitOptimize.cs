public class CharacterHitOptimize
{
	private const float COOLDOWN_TIME_MS = 1000f;

	private double LastHitTime;

	public bool IsInCooling()
	{
		return Time.Instance.WorldTime - LastHitTime < 1000.0;
	}

	public void UpdateLastHitTime()
	{
		LastHitTime = Time.Instance.WorldTime;
	}
}
