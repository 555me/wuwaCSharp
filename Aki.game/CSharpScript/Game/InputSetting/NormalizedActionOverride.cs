using System.Collections.Generic;
using CSharpScript.Game.Module.KeySetting;

namespace CSharpScript.Game.InputSetting;

public class NormalizedActionOverride
{
	public string ActionName = "";

	public EInputBindingType BindingType;

	public EKeySettingExclusiveType ExclusiveType;

	public int Version;

	public List<string> KeyNameList = new List<string>();
}
