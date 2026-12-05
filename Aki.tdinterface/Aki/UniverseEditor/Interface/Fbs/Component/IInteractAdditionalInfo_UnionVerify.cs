using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IInteractAdditionalInfo_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IInteractAdditionalInfo_Union)typeId switch
		{
			IInteractAdditionalInfo_Union.IInteractAdditionalInfo => IInteractAdditionalInfoVerify.Verify(verifier, tablePos), 
			IInteractAdditionalInfo_Union.IFishingPointAdditionalInfo => IFishingPointAdditionalInfoVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
