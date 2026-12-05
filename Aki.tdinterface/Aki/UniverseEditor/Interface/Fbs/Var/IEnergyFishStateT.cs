namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IEnergyFishStateT
{
	public EEnergyFishState Type { get; set; }

	public IEnergyFishStateT()
	{
		Type = EEnergyFishState.Spline;
	}
}
