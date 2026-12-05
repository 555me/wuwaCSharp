using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IPhotographTarget_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPhotographTarget_Union)typeId switch
		{
			IPhotographTarget_Union.IPhotographTarget => IPhotographTargetVerify.Verify(verifier, tablePos), 
			IPhotographTarget_Union.IPhotographTargetPlayer => IPhotographTargetPlayerVerify.Verify(verifier, tablePos), 
			IPhotographTarget_Union.IPhotographTargetRolesOnScene => IPhotographTargetRolesOnSceneVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
