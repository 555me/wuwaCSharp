using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ILongPressInteractStyleConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ILongPressInteractStyleConfig_Union)typeId switch
		{
			ILongPressInteractStyleConfig_Union.ILongPressInteractStyleConfig => ILongPressInteractStyleConfigVerify.Verify(verifier, tablePos), 
			ILongPressInteractStyleConfig_Union.ILongPressInteractStyleConfigDefault => ILongPressInteractStyleConfigDefaultVerify.Verify(verifier, tablePos), 
			ILongPressInteractStyleConfig_Union.ILongPressInteractStyleConfigTimeBackInteract => ILongPressInteractStyleConfigTimeBackInteractVerify.Verify(verifier, tablePos), 
			ILongPressInteractStyleConfig_Union.ILongPressInteractStyleSwordRider => ILongPressInteractStyleSwordRiderVerify.Verify(verifier, tablePos), 
			ILongPressInteractStyleConfig_Union.ILongPressInteractStyleCoreFix => ILongPressInteractStyleCoreFixVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
