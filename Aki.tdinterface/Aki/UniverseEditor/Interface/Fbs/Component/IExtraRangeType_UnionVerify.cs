using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IExtraRangeType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IExtraRangeType_Union)typeId switch
		{
			IExtraRangeType_Union.IExtraRangeType => IExtraRangeTypeVerify.Verify(verifier, tablePos), 
			IExtraRangeType_Union.ISunSpiritBlockExtraRange => ISunSpiritBlockExtraRangeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
