using System;
using System.Collections.Generic;

public class QuestTreeNodeTarget : IQuestTreeNodeTarget
{
	public EQuestTreeNodeTargetType Type { get; set; }

	public string? Text { get; set; }

	public string? TextKey { get; set; }

	public List<object>? TextParam { get; set; }

	public bool? IsFinished { get; set; }

	public int? HelpId { get; set; }

	public int? GotoId { get; set; }

	public Action? OnGoto { get; set; }
}
