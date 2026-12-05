namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISendPhoneMessageT
{
	public EPhoneSystemInteractType Type { get; set; }

	public IPhoneRecordActionConfigT PhoneRecordActionConfig { get; set; }

	public ISendPhoneMessageT()
	{
		Type = EPhoneSystemInteractType.SendPhoneMessage;
		PhoneRecordActionConfig = null;
	}
}
