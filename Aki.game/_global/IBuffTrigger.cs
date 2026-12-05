public interface IBuffTrigger
{
	int ActiveHandleId { get; }

	BaseBuffComponent? InstigatorBuffComponent { get; }

	bool TryExecute(Partial_RequirementPayload payload, IBuffComponent opponentBuffComp);
}
