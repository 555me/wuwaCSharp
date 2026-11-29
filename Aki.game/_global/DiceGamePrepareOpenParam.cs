public sealed class DiceGamePrepareOpenParam
{
	public int ActivityId { get; init; }

	public int NpcId { get; init; }

	public int InstanceId { get; init; }

	public int? LoadoutIndex { get; init; }

	public int? BetAmount { get; init; }

	public bool LeaveInstanceOnClose { get; init; }
}
