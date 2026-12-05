using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IInitState_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IInitState_Union)typeId switch
		{
			IInitState_Union.IInitState => IInitStateVerify.Verify(verifier, tablePos), 
			IInitState_Union.IInitStateBirth => IInitStateBirthVerify.Verify(verifier, tablePos), 
			IInitState_Union.IInitStateStandby => IInitStateStandbyVerify.Verify(verifier, tablePos), 
			IInitState_Union.IInitStateMagneticStorm => IInitStateMagneticStormVerify.Verify(verifier, tablePos), 
			IInitState_Union.IInitStateWuYinQu => IInitStateWuYinQuVerify.Verify(verifier, tablePos), 
			IInitState_Union.IInitStateBarrierLock => IInitStateBarrierLockVerify.Verify(verifier, tablePos), 
			IInitState_Union.IInitStateDigital => IInitStateDigitalVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
