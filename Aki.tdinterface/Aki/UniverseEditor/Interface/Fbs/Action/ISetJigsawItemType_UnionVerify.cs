using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISetJigsawItemType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISetJigsawItemType_Union)typeId switch
		{
			ISetJigsawItemType_Union.ISetJigsawItemType => ISetJigsawItemTypeVerify.Verify(verifier, tablePos), 
			ISetJigsawItemType_Union.IMoveJigsawItem => IMoveJigsawItemVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
