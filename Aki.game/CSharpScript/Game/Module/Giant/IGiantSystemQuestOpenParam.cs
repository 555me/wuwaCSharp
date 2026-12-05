using Aki.Protocol;

namespace CSharpScript.Game.Module.Giant;

public interface IGiantSystemQuestOpenParam
{
	GiantEcoNetType EcoType { get; set; }

	bool? GuideOnly { get; set; }
}
