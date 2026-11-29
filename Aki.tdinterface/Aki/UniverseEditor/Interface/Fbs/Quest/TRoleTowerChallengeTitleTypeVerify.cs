using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TRoleTowerChallengeTitleTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TRoleTowerChallengeTitleType)typeId switch
		{
			TRoleTowerChallengeTitleType.IRoleTowerChallengeTitleCurrentFloor => IRoleTowerChallengeTitleCurrentFloorVerify.Verify(verifier, tablePos), 
			TRoleTowerChallengeTitleType.IRoleTowerChallengeTitleKillProgress => IRoleTowerChallengeTitleKillProgressVerify.Verify(verifier, tablePos), 
			TRoleTowerChallengeTitleType.IRoleTowerChallengeTitlePhantomExp => IRoleTowerChallengeTitlePhantomExpVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
