namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IClientTriggerComponentT
{
	public bool Disabled { get; set; }

	public ITriggerMatchConfigT TriggerMatch { get; set; }

	public ITriggeredConfigT OnTriggerEnter { get; set; }

	public ITriggeredConfigT OnTriggerExit { get; set; }

	public byte NullMask { get; set; }

	public IClientTriggerComponentT()
	{
		Disabled = false;
		TriggerMatch = null;
		OnTriggerEnter = null;
		OnTriggerExit = null;
		NullMask = 0;
	}
}
