using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TGroupAiOptionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TGroupAiOption)typeId switch
		{
			TGroupAiOption.IGroupAiModeDefault => IGroupAiModeDefaultVerify.Verify(verifier, tablePos), 
			TGroupAiOption.IGroupAiMonsterEcology => IGroupAiMonsterEcologyVerify.Verify(verifier, tablePos), 
			TGroupAiOption.IGroupAiPatrol => IGroupAiPatrolVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
