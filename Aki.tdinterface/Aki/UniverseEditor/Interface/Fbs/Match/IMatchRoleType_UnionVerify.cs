using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Match;

public static class IMatchRoleType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IMatchRoleType_Union)typeId switch
		{
			IMatchRoleType_Union.IMatchRoleType => IMatchRoleTypeVerify.Verify(verifier, tablePos), 
			IMatchRoleType_Union.IMatchPlayerRole => IMatchPlayerRoleVerify.Verify(verifier, tablePos), 
			IMatchRoleType_Union.IMatchPhantomRole => IMatchPhantomRoleVerify.Verify(verifier, tablePos), 
			IMatchRoleType_Union.IMatchAssistCharacterRole => IMatchAssistCharacterRoleVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
