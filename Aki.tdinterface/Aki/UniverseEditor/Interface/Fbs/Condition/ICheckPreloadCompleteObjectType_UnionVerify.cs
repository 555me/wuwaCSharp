using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class ICheckPreloadCompleteObjectType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ICheckPreloadCompleteObjectType_Union)typeId switch
		{
			ICheckPreloadCompleteObjectType_Union.ICheckPreloadCompleteObjectType => ICheckPreloadCompleteObjectTypeVerify.Verify(verifier, tablePos), 
			ICheckPreloadCompleteObjectType_Union.ICheckPreloadCompleteLinkResource => ICheckPreloadCompleteLinkResourceVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
