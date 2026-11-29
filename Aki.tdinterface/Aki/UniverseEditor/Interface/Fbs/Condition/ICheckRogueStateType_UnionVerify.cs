using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class ICheckRogueStateType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ICheckRogueStateType_Union)typeId switch
		{
			ICheckRogueStateType_Union.ICheckRogueStateType => ICheckRogueStateTypeVerify.Verify(verifier, tablePos), 
			ICheckRogueStateType_Union.ICheckRogueTalent => ICheckRogueTalentVerify.Verify(verifier, tablePos), 
			ICheckRogueStateType_Union.ICheckRogueMiracleCreation => ICheckRogueMiracleCreationVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
