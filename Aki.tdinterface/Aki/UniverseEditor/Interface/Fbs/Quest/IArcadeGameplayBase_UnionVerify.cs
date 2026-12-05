using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IArcadeGameplayBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IArcadeGameplayBase_Union)typeId switch
		{
			IArcadeGameplayBase_Union.IArcadeGameplayBase => IArcadeGameplayBaseVerify.Verify(verifier, tablePos), 
			IArcadeGameplayBase_Union.IArcadeGameplayDropCatch => IArcadeGameplayDropCatchVerify.Verify(verifier, tablePos), 
			IArcadeGameplayBase_Union.IArcadeGameplayTetrisBoardGame => IArcadeGameplayTetrisBoardGameVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
