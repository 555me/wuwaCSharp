using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Module.Menu;

namespace CSharpScript.Game.InputSetting;

public class NormalizedOneDeviceInputSetting
{
	public InputSettingDevice Device;

	public EInputControllerType InputControllerType;

	public List<NormalizedActionOverride> ActionOverrides = new List<NormalizedActionOverride>();

	public List<NormalizedAxisOverride> AxisOverrides = new List<NormalizedAxisOverride>();

	public List<NormalizedCombinationActionOverride> CombinationActionOverrides = new List<NormalizedCombinationActionOverride>();

	public List<NormalizedCombinationAxisOverride> CombinationAxisOverrides = new List<NormalizedCombinationAxisOverride>();
}
