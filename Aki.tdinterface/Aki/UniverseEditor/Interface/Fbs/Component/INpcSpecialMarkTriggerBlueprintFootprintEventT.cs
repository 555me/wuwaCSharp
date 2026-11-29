namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INpcSpecialMarkTriggerBlueprintFootprintEventT
{
	public ESpecialNpcMarkType Type { get; set; }

	public string ConfigDa { get; set; }

	public INpcSpecialMarkTriggerBlueprintFootprintEventT()
	{
		Type = ESpecialNpcMarkType.TrafficLight;
		ConfigDa = null;
	}
}
