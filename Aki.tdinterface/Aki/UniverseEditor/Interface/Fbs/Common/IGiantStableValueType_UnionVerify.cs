using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public static class IGiantStableValueType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IGiantStableValueType_Union)typeId switch
		{
			IGiantStableValueType_Union.IGiantStableValueType => IGiantStableValueTypeVerify.Verify(verifier, tablePos), 
			IGiantStableValueType_Union.IGiantStableValueRegion => IGiantStableValueRegionVerify.Verify(verifier, tablePos), 
			IGiantStableValueType_Union.IGiantStableValueTotal => IGiantStableValueTotalVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
