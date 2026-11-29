using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IDestroyDynamicEntitiesType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IDestroyDynamicEntitiesType_Union)typeId switch
		{
			IDestroyDynamicEntitiesType_Union.IDestroyDynamicEntitiesType => IDestroyDynamicEntitiesTypeVerify.Verify(verifier, tablePos), 
			IDestroyDynamicEntitiesType_Union.IDestroyVisionDisplay => IDestroyVisionDisplayVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
