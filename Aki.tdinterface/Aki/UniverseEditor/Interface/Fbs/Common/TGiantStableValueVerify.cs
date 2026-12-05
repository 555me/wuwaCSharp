using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public static class TGiantStableValueVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TGiantStableValue)typeId switch
		{
			TGiantStableValue.IGiantStableValueRegion => IGiantStableValueRegionVerify.Verify(verifier, tablePos), 
			TGiantStableValue.IGiantStableValueTotal => IGiantStableValueTotalVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
