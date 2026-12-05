using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IPhotographCameraTransformBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPhotographCameraTransformBase_Union)typeId switch
		{
			IPhotographCameraTransformBase_Union.IPhotographCameraTransformBase => IPhotographCameraTransformBaseVerify.Verify(verifier, tablePos), 
			IPhotographCameraTransformBase_Union.IPhotographCameraTransformAbsolute => IPhotographCameraTransformAbsoluteVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
