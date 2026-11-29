using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public static class TTipsActorTransformResultVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TTipsActorTransformResult)typeId switch
		{
			TTipsActorTransformResult.IAbsoluteTipsActorTransformResult => IAbsoluteTipsActorTransformResultVerify.Verify(verifier, tablePos), 
			TTipsActorTransformResult.IRelativeTipsActorTransformResult => IRelativeTipsActorTransformResultVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
