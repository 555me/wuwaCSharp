using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IPhotographSubTarget_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPhotographSubTarget_Union)typeId switch
		{
			IPhotographSubTarget_Union.IPhotographSubTarget => IPhotographSubTargetVerify.Verify(verifier, tablePos), 
			IPhotographSubTarget_Union.IPhotographSubTargetSpecificRole => IPhotographSubTargetSpecificRoleVerify.Verify(verifier, tablePos), 
			IPhotographSubTarget_Union.IPhotographSubTargetAnyRole => IPhotographSubTargetAnyRoleVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
