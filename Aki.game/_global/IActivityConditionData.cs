using System;
using System.Collections.Generic;

public interface IActivityConditionData
{
	int ConditionId { get; set; }

	string ConditionTextId { get; set; }

	bool IsFinished { get; set; }

	int AccessId { get; set; }

	int AccessType { get; set; }

	object[]? TextParam { get; set; }

	Action? OnJump { get; set; }

	List<IActivityConditionData> ChildDataList { get; set; }

	bool IsChild { get; set; }
}
