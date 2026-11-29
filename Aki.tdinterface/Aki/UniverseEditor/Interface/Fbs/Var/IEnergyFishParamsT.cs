namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IEnergyFishParamsT
{
	public EParamsPreset Type { get; set; }

	public TEnergyFishStateUnion State { get; set; }

	public IEnergyFishParamsT()
	{
		Type = EParamsPreset.Decal;
		State = null;
	}
}
