using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TSystemOptionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TSystemOption)typeId switch
		{
			TSystemOption.IGravityControlOption => IGravityControlOptionVerify.Verify(verifier, tablePos), 
			TSystemOption.ILiveInteractScOption => ILiveInteractScOptionVerify.Verify(verifier, tablePos), 
			TSystemOption.IPermanentRogueRandomEvent => IPermanentRogueRandomEventVerify.Verify(verifier, tablePos), 
			TSystemOption.IRogueRandomEventOption => IRogueRandomEventOptionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
