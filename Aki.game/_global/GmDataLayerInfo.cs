using System.Collections.Generic;

public class GmDataLayerInfo(HashSet<string> loadDataLayers, HashSet<string> unloadDataLayers)
{
	public HashSet<string> LoadDataLayers { get; set; } = loadDataLayers;

	public HashSet<string> UnloadDataLayers { get; set; } = unloadDataLayers;
}
