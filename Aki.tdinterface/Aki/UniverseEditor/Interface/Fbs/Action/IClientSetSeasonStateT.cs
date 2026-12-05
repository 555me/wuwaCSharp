namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientSetSeasonStateT
{
	public int VolumeId { get; set; }

	public TClientSetSeasonStateUnion Config { get; set; }

	public IClientSetSeasonStateT()
	{
		VolumeId = 0;
		Config = null;
	}
}
