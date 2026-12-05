using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ITrackingEventTypeBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITrackingEventTypeBase_Union)typeId switch
		{
			ITrackingEventTypeBase_Union.ITrackingEventTypeBase => ITrackingEventTypeBaseVerify.Verify(verifier, tablePos), 
			ITrackingEventTypeBase_Union.IEasterEggTrackingEvent => IEasterEggTrackingEventVerify.Verify(verifier, tablePos), 
			ITrackingEventTypeBase_Union.IMotorParkourTrackingEvent => IMotorParkourTrackingEventVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
