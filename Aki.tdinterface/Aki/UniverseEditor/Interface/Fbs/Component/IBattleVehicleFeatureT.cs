namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IBattleVehicleFeatureT
{
	public EVehicleFeatureFlag Type { get; set; }

	public IBattleVehicleFeatureT()
	{
		Type = EVehicleFeatureFlag.None;
	}
}
