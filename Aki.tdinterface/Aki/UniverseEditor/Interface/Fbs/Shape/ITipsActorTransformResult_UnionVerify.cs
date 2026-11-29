using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public static class ITipsActorTransformResult_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITipsActorTransformResult_Union)typeId switch
		{
			ITipsActorTransformResult_Union.ITipsActorTransformResult => ITipsActorTransformResultVerify.Verify(verifier, tablePos), 
			ITipsActorTransformResult_Union.IAbsoluteTipsActorTransformResult => IAbsoluteTipsActorTransformResultVerify.Verify(verifier, tablePos), 
			ITipsActorTransformResult_Union.IRelativeTipsActorTransformResult => IRelativeTipsActorTransformResultVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
