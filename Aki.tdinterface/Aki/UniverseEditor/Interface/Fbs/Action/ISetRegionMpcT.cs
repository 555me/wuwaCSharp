namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetRegionMpcT
{
	public ERegionConfigType Type { get; set; }

	public int RegionMpcId { get; set; }

	public ISetRegionMpcT()
	{
		Type = ERegionConfigType.Mpc;
		RegionMpcId = 0;
	}
}
