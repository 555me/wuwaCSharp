using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ILowMemorySceneSwitchT
{
	public ESpecialProcess Type { get; set; }

	public List<TOperationUnion> Operations { get; set; }

	public ILowMemorySceneSwitchT()
	{
		Type = ESpecialProcess.LowMemorySceneSwitch;
		Operations = null;
	}
}
