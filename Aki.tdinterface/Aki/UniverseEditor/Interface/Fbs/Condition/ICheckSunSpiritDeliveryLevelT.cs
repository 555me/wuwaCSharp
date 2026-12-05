namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckSunSpiritDeliveryLevelT
{
	public ECheckSystemStateType Type { get; set; }

	public int Level { get; set; }

	public ICheckSunSpiritDeliveryLevelT()
	{
		Type = ECheckSystemStateType.TrackMoonBuilding;
		Level = 0;
	}
}
