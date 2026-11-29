namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INpcSpecialMarkTrafficLightT
{
	public ESpecialNpcMarkType Type { get; set; }

	public INpcSpecialMarkTrafficLightT()
	{
		Type = ESpecialNpcMarkType.TrafficLight;
	}
}
