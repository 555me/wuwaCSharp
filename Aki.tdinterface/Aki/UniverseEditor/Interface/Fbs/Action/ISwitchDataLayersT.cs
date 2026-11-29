using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISwitchDataLayersT
{
	public List<int> LoadDataLayers { get; set; }

	public List<int> UnloadDataLayers { get; set; }

	public ISwitchDataLayersTransitionWithSequenceT TransitionOption { get; set; }

	public string MaterialDataForLoadedLayers { get; set; }

	public string MaterialDataForUnloadLayers { get; set; }

	public ISwitchDataLayersT()
	{
		LoadDataLayers = null;
		UnloadDataLayers = null;
		TransitionOption = null;
		MaterialDataForLoadedLayers = null;
		MaterialDataForUnloadLayers = null;
	}
}
