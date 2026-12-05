using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TInitStateVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TInitState)typeId switch
		{
			TInitState.IInitStateBarrierLock => IInitStateBarrierLockVerify.Verify(verifier, tablePos), 
			TInitState.IInitStateBirth => IInitStateBirthVerify.Verify(verifier, tablePos), 
			TInitState.IInitStateDigital => IInitStateDigitalVerify.Verify(verifier, tablePos), 
			TInitState.IInitStateMagneticStorm => IInitStateMagneticStormVerify.Verify(verifier, tablePos), 
			TInitState.IInitStateStandby => IInitStateStandbyVerify.Verify(verifier, tablePos), 
			TInitState.IInitStateWuYinQu => IInitStateWuYinQuVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
