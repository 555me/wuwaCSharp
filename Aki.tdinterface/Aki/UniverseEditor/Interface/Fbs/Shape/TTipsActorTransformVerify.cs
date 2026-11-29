using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public static class TTipsActorTransformVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TTipsActorTransform)typeId switch
		{
			TTipsActorTransform.IAbsoluteTipActorTransform => IAbsoluteTipActorTransformVerify.Verify(verifier, tablePos), 
			TTipsActorTransform.IRelativeTipActorTransform => IRelativeTipActorTransformVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
