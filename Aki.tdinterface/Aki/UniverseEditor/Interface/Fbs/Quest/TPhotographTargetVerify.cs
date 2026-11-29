using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TPhotographTargetVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TPhotographTarget)typeId switch
		{
			TPhotographTarget.IPhotographTargetPlayer => IPhotographTargetPlayerVerify.Verify(verifier, tablePos), 
			TPhotographTarget.IPhotographTargetRolesOnScene => IPhotographTargetRolesOnSceneVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
