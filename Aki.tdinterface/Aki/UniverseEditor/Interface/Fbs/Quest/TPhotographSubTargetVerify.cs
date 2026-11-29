using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TPhotographSubTargetVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TPhotographSubTarget)typeId switch
		{
			TPhotographSubTarget.IPhotographSubTargetAnyRole => IPhotographSubTargetAnyRoleVerify.Verify(verifier, tablePos), 
			TPhotographSubTarget.IPhotographSubTargetSpecificRole => IPhotographSubTargetSpecificRoleVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
