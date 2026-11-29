using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public static class ITipActorTransform_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITipActorTransform_Union)typeId switch
		{
			ITipActorTransform_Union.ITipActorTransform => ITipActorTransformVerify.Verify(verifier, tablePos), 
			ITipActorTransform_Union.IAbsoluteTipActorTransform => IAbsoluteTipActorTransformVerify.Verify(verifier, tablePos), 
			ITipActorTransform_Union.IRelativeTipActorTransform => IRelativeTipActorTransformVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
