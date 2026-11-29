using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public static class TTwoDimensionOutlineNodeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TTwoDimensionOutlineNode)typeId switch
		{
			TTwoDimensionOutlineNode.ITwoDimensionOutlineFolderNode => ITwoDimensionOutlineFolderNodeVerify.Verify(verifier, tablePos), 
			TTwoDimensionOutlineNode.ITwoDimensionOutlineItemNode => ITwoDimensionOutlineItemNodeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
