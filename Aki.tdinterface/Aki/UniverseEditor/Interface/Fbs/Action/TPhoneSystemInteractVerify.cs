using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TPhoneSystemInteractVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TPhoneSystemInteract)typeId switch
		{
			TPhoneSystemInteract.IDeletePhoneMessage => IDeletePhoneMessageVerify.Verify(verifier, tablePos), 
			TPhoneSystemInteract.IFlowOpenPhoneMessage => IFlowOpenPhoneMessageVerify.Verify(verifier, tablePos), 
			TPhoneSystemInteract.IOpenPhoneMessageBoard => IOpenPhoneMessageBoardVerify.Verify(verifier, tablePos), 
			TPhoneSystemInteract.ISendPhoneMessage => ISendPhoneMessageVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
