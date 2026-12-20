using System;
using System.Collections.Generic;

public class ActivityConditionData : IActivityConditionData
{
	public int ConditionId { get; set; }

	public string ConditionTextId { get; set; }

	public bool IsFinished { get; set; }

	public int AccessId { get; set; }

	public int AccessType { get; set; }

	public object[]? TextParam { get; set; }

	public Action? OnJump { get; set; }

	public List<IActivityConditionData> ChildDataList { get; set; }

	public bool IsChild { get; set; }
}
