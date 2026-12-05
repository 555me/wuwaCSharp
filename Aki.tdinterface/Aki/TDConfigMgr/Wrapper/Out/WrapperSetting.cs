using System.Collections.Generic;

namespace Aki.TDConfigMgr.Wrapper.Out;

[StaticVariableRuleIgnore]
public static class WrapperSetting
{
	public const bool UseFb = true;

	public const int UniverseEditorConfigPakchunkIndex = 43;

	public static readonly Dictionary<string, HashSet<string>> SkipVerifyFields = new Dictionary<string, HashSet<string>> { 
	{
		"IEntityBundleChildInfo",
		new HashSet<string> { "DiffDataByBundle" }
	} };

	public static bool IsSkipVerifyField(string interfaceName, string fieldName)
	{
		if (SkipVerifyFields.TryGetValue(interfaceName, out HashSet<string> value))
		{
			return value.Contains(fieldName);
		}
		return false;
	}
}
