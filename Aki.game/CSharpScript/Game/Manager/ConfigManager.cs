using CSharpScript.Core.Framework;

namespace CSharpScript.Game.Manager;

public class ConfigManager : ConfigManagerBase
{
	[StaticVariableRuleIgnore]
	public static readonly ConfigManager Instance = new ConfigManager();
}
