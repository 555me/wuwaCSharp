namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IEnergyFishStateConfigT
{
	public string State { get; set; }

	public TEnergyFishStateUnion Params { get; set; }

	public IEnergyFishStateConfigT()
	{
		State = null;
		Params = null;
	}
}
