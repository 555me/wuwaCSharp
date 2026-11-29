using System.Collections.Generic;
using CSharpScript.Game.Module.KeySetting;

namespace CSharpScript.Game.InputSetting;

public class NormalizedCombinationActionOverride
{
	public string ActionName = "";

	public EInputBindingType BindingType;

	public EKeySettingExclusiveType ExclusiveType;

	public int Version;

	public Dictionary<string, string> KeyMap = new Dictionary<string, string>();
}
