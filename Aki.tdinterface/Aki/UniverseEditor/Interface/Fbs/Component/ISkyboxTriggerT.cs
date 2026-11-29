namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISkyboxTriggerT
{
	public ETriggerMode Type { get; set; }

	public ISkyboxTriggerT()
	{
		Type = ETriggerMode.Distance;
	}
}
