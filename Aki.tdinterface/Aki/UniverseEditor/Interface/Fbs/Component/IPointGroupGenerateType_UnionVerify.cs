using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IPointGroupGenerateType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPointGroupGenerateType_Union)typeId switch
		{
			IPointGroupGenerateType_Union.IPointGroupGenerateType => IPointGroupGenerateTypeVerify.Verify(verifier, tablePos), 
			IPointGroupGenerateType_Union.IPointGroupByLayer => IPointGroupByLayerVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
