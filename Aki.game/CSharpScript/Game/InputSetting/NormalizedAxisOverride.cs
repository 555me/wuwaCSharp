using System.Collections.Generic;
using CSharpScript.Game.Module.KeySetting;

namespace CSharpScript.Game.InputSetting;

public class NormalizedAxisOverride
{
	public string AxisName = "";

	public EInputBindingType BindingType;

	public EKeySettingExclusiveType ExclusiveType;

	public int Version;

	public Dictionary<string, float> KeyScaleMap = new Dictionary<string, float>();
}
