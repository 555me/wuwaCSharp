using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TLongPressInteractStyleConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TLongPressInteractStyleConfig)typeId switch
		{
			TLongPressInteractStyleConfig.ILongPressInteractStyleConfigDefault => ILongPressInteractStyleConfigDefaultVerify.Verify(verifier, tablePos), 
			TLongPressInteractStyleConfig.ILongPressInteractStyleConfigTimeBackInteract => ILongPressInteractStyleConfigTimeBackInteractVerify.Verify(verifier, tablePos), 
			TLongPressInteractStyleConfig.ILongPressInteractStyleCoreFix => ILongPressInteractStyleCoreFixVerify.Verify(verifier, tablePos), 
			TLongPressInteractStyleConfig.ILongPressInteractStyleSwordRider => ILongPressInteractStyleSwordRiderVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
