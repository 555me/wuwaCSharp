using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.Module.Sheriff;

[JsonConverter(typeof(SheriffQuestionJsonConfigConverter))]
public interface ISheriffQuestionJsonConfig
{
	int QuestionId { get; set; }

	List<ISheriffQuestionResultJsonConfig> ResultConfigs { get; set; }
}
