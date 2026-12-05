using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TTrackingEventTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TTrackingEventType)typeId switch
		{
			TTrackingEventType.IEasterEggTrackingEvent => IEasterEggTrackingEventVerify.Verify(verifier, tablePos), 
			TTrackingEventType.IMotorParkourTrackingEvent => IMotorParkourTrackingEventVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
