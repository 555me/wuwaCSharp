namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INpcSpecialMarkBaseT
{
	public ESpecialNpcMarkType Type { get; set; }

	public INpcSpecialMarkBaseT()
	{
		Type = ESpecialNpcMarkType.TrafficLight;
	}
}
