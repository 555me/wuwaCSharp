using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class ICheckSpringFestivalGameplayType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ICheckSpringFestivalGameplayType_Union)typeId switch
		{
			ICheckSpringFestivalGameplayType_Union.ICheckSpringFestivalGameplayType => ICheckSpringFestivalGameplayTypeVerify.Verify(verifier, tablePos), 
			ICheckSpringFestivalGameplayType_Union.ICheckSpringFestivalMixDrinksCompleted => ICheckSpringFestivalMixDrinksCompletedVerify.Verify(verifier, tablePos), 
			ICheckSpringFestivalGameplayType_Union.ICheckSpringFestivalGuessJokerCompleted => ICheckSpringFestivalGuessJokerCompletedVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
