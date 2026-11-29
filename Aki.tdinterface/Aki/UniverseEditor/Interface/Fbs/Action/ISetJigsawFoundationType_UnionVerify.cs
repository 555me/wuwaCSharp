using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISetJigsawFoundationType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISetJigsawFoundationType_Union)typeId switch
		{
			ISetJigsawFoundationType_Union.ISetJigsawFoundationType => ISetJigsawFoundationTypeVerify.Verify(verifier, tablePos), 
			ISetJigsawFoundationType_Union.ISetPieceState => ISetPieceStateVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
