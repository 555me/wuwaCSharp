using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISpecialCustomLoadingOption_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISpecialCustomLoadingOption_Union)typeId switch
		{
			ISpecialCustomLoadingOption_Union.ISpecialCustomLoadingOption => ISpecialCustomLoadingOptionVerify.Verify(verifier, tablePos), 
			ISpecialCustomLoadingOption_Union.IHonamiStoryCustomLoading => IHonamiStoryCustomLoadingVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
