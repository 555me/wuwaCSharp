using System;
using System.Collections.Generic;

public interface IQuestTreeNodeTarget
{
	EQuestTreeNodeTargetType Type { get; set; }

	string? Text { get; set; }

	string? TextKey { get; set; }

	List<object>? TextParam { get; set; }

	bool? IsFinished { get; set; }

	int? HelpId { get; set; }

	int? GotoId { get; set; }

	Action? OnGoto { get; set; }
}
