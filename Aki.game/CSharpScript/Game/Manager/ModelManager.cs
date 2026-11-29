using CSharpScript.Core.Framework;

namespace CSharpScript.Game.Manager;

public class ModelManager : ModelManagerBase
{
	[StaticVariableRuleIgnore]
	public static readonly ModelManager Instance = new ModelManager();

	public bool IsInit = true;
}
