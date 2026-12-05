namespace Aki.TDConfigMgr.Component;

public class ClientTriggerComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public ITriggerMatchConfig TriggerMatch;

	public ITriggeredConfig OnTriggerEnter;

	public ITriggeredConfig OnTriggerExit;
}
