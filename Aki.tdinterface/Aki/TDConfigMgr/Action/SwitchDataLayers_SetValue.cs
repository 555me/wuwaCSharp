using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class SwitchDataLayers_SetValue
{
	public List<int> LoadDataLayers;

	public List<int> UnloadDataLayers;

	public ISwitchDataLayersTransitionWithSequence? TransitionOption;

	public string? MaterialDataForLoadedLayers;

	public string? MaterialDataForUnloadLayers;
}
