using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IFanInteractType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IFanInteractType_Union)typeId switch
		{
			IFanInteractType_Union.IFanInteractType => IFanInteractTypeVerify.Verify(verifier, tablePos), 
			IFanInteractType_Union.IFanInteractByHit => IFanInteractByHitVerify.Verify(verifier, tablePos), 
			IFanInteractType_Union.IFanInteractByFKey => IFanInteractByFKeyVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
