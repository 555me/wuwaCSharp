namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IEntityDistanceLimitingConditionT
{
	public int EntityId { get; set; }

	public float MaxDistance { get; set; }

	public float OverMaxCountdown { get; set; }

	public IEntityDistanceLimitingConditionT()
	{
		EntityId = 0;
		MaxDistance = 0f;
		OverMaxCountdown = 0f;
	}
}
