using System.Collections.Generic;

namespace CSharpScript.Game.Module.Sheriff;

public class SheriffQuestionResultJsonConfig : ISheriffQuestionResultJsonConfig
{
	public List<int> ClueCombination { get; set; } = new List<int>();

	public List<string> ReasoningStateId { get; set; } = new List<string>();

	public List<string> ResultDesc { get; set; } = new List<string>();

	public int? NextQuestionId { get; set; }

	public int? CaseProgressId { get; set; }

	public int? EndingId { get; set; }
}
