using UnrealEngine;

public interface IGameBudgetOnceTaskGroup
{
	FName GroupId { get; }

	int Priority { get; }

	bool IsEmpty();

	void Consume();
}
