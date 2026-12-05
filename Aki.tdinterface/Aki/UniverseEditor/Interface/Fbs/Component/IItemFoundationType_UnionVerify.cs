using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IItemFoundationType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IItemFoundationType_Union)typeId switch
		{
			IItemFoundationType_Union.IItemFoundationType => IItemFoundationTypeVerify.Verify(verifier, tablePos), 
			IItemFoundationType_Union.ICategoryMatchingFoundation => ICategoryMatchingFoundationVerify.Verify(verifier, tablePos), 
			IItemFoundationType_Union.IBuildingBlockFoundation => IBuildingBlockFoundationVerify.Verify(verifier, tablePos), 
			IItemFoundationType_Union.IPulseDeviceFoundation => IPulseDeviceFoundationVerify.Verify(verifier, tablePos), 
			IItemFoundationType_Union.IRangeAdsorptionFoundation => IRangeAdsorptionFoundationVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
