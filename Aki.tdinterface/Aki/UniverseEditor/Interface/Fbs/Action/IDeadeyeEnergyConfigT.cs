namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDeadeyeEnergyConfigT
{
	public int MaxEnergy { get; set; }

	public int BulletConsumption { get; set; }

	public int TimeConsumption { get; set; }

	public IDeadeyeEnergyConfigT()
	{
		MaxEnergy = 0;
		BulletConsumption = 0;
		TimeConsumption = 0;
	}
}
