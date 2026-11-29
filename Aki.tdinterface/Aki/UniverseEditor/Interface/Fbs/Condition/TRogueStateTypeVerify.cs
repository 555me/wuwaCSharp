using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class TRogueStateTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TRogueStateType)typeId switch
		{
			TRogueStateType.ICheckRogueMiracleCreation => ICheckRogueMiracleCreationVerify.Verify(verifier, tablePos), 
			TRogueStateType.ICheckRogueTalent => ICheckRogueTalentVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
