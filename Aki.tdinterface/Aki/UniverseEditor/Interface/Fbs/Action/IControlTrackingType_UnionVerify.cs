using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IControlTrackingType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IControlTrackingType_Union)typeId switch
		{
			IControlTrackingType_Union.IControlTrackingType => IControlTrackingTypeVerify.Verify(verifier, tablePos), 
			IControlTrackingType_Union.IControlTrackingSelf => IControlTrackingSelfVerify.Verify(verifier, tablePos), 
			IControlTrackingType_Union.IControlTrackingOther => IControlTrackingOtherVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
