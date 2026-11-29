using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.Module.Sheriff;

[JsonConverter(typeof(SheriffQuestionResultJsonConfigConverter))]
public interface ISheriffQuestionResultJsonConfig
{
	List<int> ClueCombination { get; set; }

	List<string> ReasoningStateId { get; set; }

	List<string> ResultDesc { get; set; }

	int? NextQuestionId { get; set; }

	int? CaseProgressId { get; set; }

	int? EndingId { get; set; }
}
