using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IRoleTowerChallengeTitleTypeBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IRoleTowerChallengeTitleTypeBase_Union)typeId switch
		{
			IRoleTowerChallengeTitleTypeBase_Union.IRoleTowerChallengeTitleTypeBase => IRoleTowerChallengeTitleTypeBaseVerify.Verify(verifier, tablePos), 
			IRoleTowerChallengeTitleTypeBase_Union.IRoleTowerChallengeTitleKillProgress => IRoleTowerChallengeTitleKillProgressVerify.Verify(verifier, tablePos), 
			IRoleTowerChallengeTitleTypeBase_Union.IRoleTowerChallengeTitlePhantomExp => IRoleTowerChallengeTitlePhantomExpVerify.Verify(verifier, tablePos), 
			IRoleTowerChallengeTitleTypeBase_Union.IRoleTowerChallengeTitleCurrentFloor => IRoleTowerChallengeTitleCurrentFloorVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
