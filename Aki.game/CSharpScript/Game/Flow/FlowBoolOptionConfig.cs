using System.Collections.Generic;

namespace CSharpScript.Game.Flow;

public class FlowBoolOptionConfig
{
	[StaticVariableRuleIgnore]
	public static readonly Dictionary<string, string> Config = new Dictionary<string, string>
	{
		{ "DisableInput", "是否禁止输入" },
		{ "DisableViewControl", "是否禁止视角控制" },
		{ "HideUi", "是否隐藏其它UI" },
		{ "CanSkip", "是否可以跳过" },
		{ "CanInteractive", "是否可以交互" }
	};
}
