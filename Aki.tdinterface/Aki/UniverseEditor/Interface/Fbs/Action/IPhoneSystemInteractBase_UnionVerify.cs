using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IPhoneSystemInteractBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPhoneSystemInteractBase_Union)typeId switch
		{
			IPhoneSystemInteractBase_Union.IPhoneSystemInteractBase => IPhoneSystemInteractBaseVerify.Verify(verifier, tablePos), 
			IPhoneSystemInteractBase_Union.ISendPhoneMessage => ISendPhoneMessageVerify.Verify(verifier, tablePos), 
			IPhoneSystemInteractBase_Union.IDeletePhoneMessage => IDeletePhoneMessageVerify.Verify(verifier, tablePos), 
			IPhoneSystemInteractBase_Union.IOpenPhoneMessageBoard => IOpenPhoneMessageBoardVerify.Verify(verifier, tablePos), 
			IPhoneSystemInteractBase_Union.IFlowOpenPhoneMessage => IFlowOpenPhoneMessageVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
