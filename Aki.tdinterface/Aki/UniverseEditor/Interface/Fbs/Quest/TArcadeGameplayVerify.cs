using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TArcadeGameplayVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TArcadeGameplay)typeId switch
		{
			TArcadeGameplay.IArcadeGameplayDropCatch => IArcadeGameplayDropCatchVerify.Verify(verifier, tablePos), 
			TArcadeGameplay.IArcadeGameplayTetrisBoardGame => IArcadeGameplayTetrisBoardGameVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
