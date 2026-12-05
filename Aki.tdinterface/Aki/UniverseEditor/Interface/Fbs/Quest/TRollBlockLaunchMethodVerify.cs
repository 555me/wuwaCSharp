using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TRollBlockLaunchMethodVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TRollBlockLaunchMethod)typeId switch
		{
			TRollBlockLaunchMethod.IRollBlockLaunchMethodInteract => IRollBlockLaunchMethodInteractVerify.Verify(verifier, tablePos), 
			TRollBlockLaunchMethod.IRollBlockLaunchMethodRange => IRollBlockLaunchMethodRangeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
