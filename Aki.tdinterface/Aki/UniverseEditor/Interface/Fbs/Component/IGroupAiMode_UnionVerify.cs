using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IGroupAiMode_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IGroupAiMode_Union)typeId switch
		{
			IGroupAiMode_Union.IGroupAiMode => IGroupAiModeVerify.Verify(verifier, tablePos), 
			IGroupAiMode_Union.IGroupAiModeDefault => IGroupAiModeDefaultVerify.Verify(verifier, tablePos), 
			IGroupAiMode_Union.IGroupAiPatrol => IGroupAiPatrolVerify.Verify(verifier, tablePos), 
			IGroupAiMode_Union.IGroupAiMonsterEcology => IGroupAiMonsterEcologyVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
