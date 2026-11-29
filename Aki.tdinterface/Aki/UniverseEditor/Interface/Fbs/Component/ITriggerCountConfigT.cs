namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITriggerCountConfigT
{
	public int TriggerCount { get; set; }

	public float TriggerInterval { get; set; }

	public ITriggerCountConfigT()
	{
		TriggerCount = 0;
		TriggerInterval = 0f;
	}
}
