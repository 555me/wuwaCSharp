using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IPullingFoundationType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPullingFoundationType_Union)typeId switch
		{
			IPullingFoundationType_Union.IPullingFoundationType => IPullingFoundationTypeVerify.Verify(verifier, tablePos), 
			IPullingFoundationType_Union.IPullingCategoryMatchingFoundation => IPullingCategoryMatchingFoundationVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
