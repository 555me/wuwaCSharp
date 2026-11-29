namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPhoneSystemInteractBaseT
{
	public EPhoneSystemInteractType Type { get; set; }

	public IPhoneSystemInteractBaseT()
	{
		Type = EPhoneSystemInteractType.SendPhoneMessage;
	}
}
