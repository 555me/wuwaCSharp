using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TControlTrackingTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TControlTrackingType)typeId switch
		{
			TControlTrackingType.IControlTrackingOther => IControlTrackingOtherVerify.Verify(verifier, tablePos), 
			TControlTrackingType.IControlTrackingSelf => IControlTrackingSelfVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
