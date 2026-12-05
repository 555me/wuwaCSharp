namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISkyboxGlobalTriggerT
{
	public ETriggerMode Type { get; set; }

	public ISkyboxGlobalTriggerT()
	{
		Type = ETriggerMode.Distance;
	}
}
