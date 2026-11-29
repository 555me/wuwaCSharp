namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetRegionConfigT
{
	public ERegionConfigType Type { get; set; }

	public ISetRegionConfigT()
	{
		Type = ERegionConfigType.Mpc;
	}
}
