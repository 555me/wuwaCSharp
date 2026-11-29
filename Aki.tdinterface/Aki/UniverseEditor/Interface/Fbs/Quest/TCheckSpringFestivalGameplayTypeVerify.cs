using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TCheckSpringFestivalGameplayTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TCheckSpringFestivalGameplayType)typeId switch
		{
			TCheckSpringFestivalGameplayType.ICheckSpringFestivalGuessJokerCompleted => ICheckSpringFestivalGuessJokerCompletedVerify.Verify(verifier, tablePos), 
			TCheckSpringFestivalGameplayType.ICheckSpringFestivalMixDrinksCompleted => ICheckSpringFestivalMixDrinksCompletedVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
