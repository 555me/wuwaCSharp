using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Actor;

public class ILevelRefDataT
{
	public string LevelPath { get; set; }

	public List<IStreamingGroupT> StreamingGroups { get; set; }

	public ILevelRefDataT()
	{
		LevelPath = null;
		StreamingGroups = null;
	}
}
