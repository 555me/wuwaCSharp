using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public static class TBuffDurationVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TBuffDuration)typeId switch
		{
			TBuffDuration.IBuffDurationInstant => IBuffDurationInstantVerify.Verify(verifier, tablePos), 
			TBuffDuration.IBuffDurationPermanent => IBuffDurationPermanentVerify.Verify(verifier, tablePos), 
			TBuffDuration.IBuffHasDuration => IBuffHasDurationVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
