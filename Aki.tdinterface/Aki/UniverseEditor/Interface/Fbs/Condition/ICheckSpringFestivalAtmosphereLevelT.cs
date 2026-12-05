namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckSpringFestivalAtmosphereLevelT
{
	public ECheckSystemStateType Type { get; set; }

	public int AtmosphereLevel { get; set; }

	public ICheckSpringFestivalAtmosphereLevelT()
	{
		Type = ECheckSystemStateType.TrackMoonBuilding;
		AtmosphereLevel = 0;
	}
}
