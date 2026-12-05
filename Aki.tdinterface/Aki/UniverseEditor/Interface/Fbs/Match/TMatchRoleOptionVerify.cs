using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Match;

public static class TMatchRoleOptionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TMatchRoleOption)typeId switch
		{
			TMatchRoleOption.IMatchAssistCharacterRole => IMatchAssistCharacterRoleVerify.Verify(verifier, tablePos), 
			TMatchRoleOption.IMatchPhantomRole => IMatchPhantomRoleVerify.Verify(verifier, tablePos), 
			TMatchRoleOption.IMatchPlayerRole => IMatchPlayerRoleVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
