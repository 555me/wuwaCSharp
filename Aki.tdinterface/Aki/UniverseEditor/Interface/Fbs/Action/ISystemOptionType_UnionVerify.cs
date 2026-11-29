using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISystemOptionType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISystemOptionType_Union)typeId switch
		{
			ISystemOptionType_Union.ISystemOptionType => ISystemOptionTypeVerify.Verify(verifier, tablePos), 
			ISystemOptionType_Union.IRogueRandomEventOption => IRogueRandomEventOptionVerify.Verify(verifier, tablePos), 
			ISystemOptionType_Union.IPermanentRogueRandomEvent => IPermanentRogueRandomEventVerify.Verify(verifier, tablePos), 
			ISystemOptionType_Union.IGravityControlOption => IGravityControlOptionVerify.Verify(verifier, tablePos), 
			ISystemOptionType_Union.ILiveInteractScOption => ILiveInteractScOptionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
