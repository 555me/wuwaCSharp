using System.Collections.Generic;

namespace CSharpScript.Game.Module.Sheriff;

public class SheriffQuestionJsonConfig : ISheriffQuestionJsonConfig
{
	public int QuestionId { get; set; }

	public List<ISheriffQuestionResultJsonConfig> ResultConfigs { get; set; } = new List<ISheriffQuestionResultJsonConfig>();
}
