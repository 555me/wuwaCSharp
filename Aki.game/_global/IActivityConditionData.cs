using System;

public interface IActivityConditionData
{
	int ConditionId { get; set; }

	string ConditionTextId { get; set; }

	bool IsFinished { get; set; }

	int AccessId { get; set; }

	int AccessType { get; set; }

	object[]? TextParam { get; set; }

	Action? OnJump { get; set; }
}
