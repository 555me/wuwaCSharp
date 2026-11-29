namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISkyboxDistanceTriggerT
{
	public ETriggerMode Type { get; set; }

	public float Distance { get; set; }

	public ISkyboxDistanceTriggerT()
	{
		Type = ETriggerMode.Distance;
		Distance = 0f;
	}
}
