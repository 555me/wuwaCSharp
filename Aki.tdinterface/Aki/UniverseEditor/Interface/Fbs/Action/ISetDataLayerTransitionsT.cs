using Aki.UniverseEditor.Interface.Fbs.Actor;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetDataLayerTransitionsT
{
	public IActorRefT VolumeActor { get; set; }

	public string MaterialDataForEnable { get; set; }

	public string MaterialDataForDisable { get; set; }

	public string VolumeEnterSeq { get; set; }

	public string VolumeOutSeq { get; set; }

	public ISetDataLayerTransitionsT()
	{
		VolumeActor = null;
		MaterialDataForEnable = null;
		MaterialDataForDisable = null;
		VolumeEnterSeq = null;
		VolumeOutSeq = null;
	}
}
