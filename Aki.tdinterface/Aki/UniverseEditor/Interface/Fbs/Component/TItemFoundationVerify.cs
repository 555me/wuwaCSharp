using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TItemFoundationVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TItemFoundation)typeId switch
		{
			TItemFoundation.IBuildingBlockFoundation => IBuildingBlockFoundationVerify.Verify(verifier, tablePos), 
			TItemFoundation.ICategoryMatchingFoundation => ICategoryMatchingFoundationVerify.Verify(verifier, tablePos), 
			TItemFoundation.IPulseDeviceFoundation => IPulseDeviceFoundationVerify.Verify(verifier, tablePos), 
			TItemFoundation.IRangeAdsorptionFoundation => IRangeAdsorptionFoundationVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
