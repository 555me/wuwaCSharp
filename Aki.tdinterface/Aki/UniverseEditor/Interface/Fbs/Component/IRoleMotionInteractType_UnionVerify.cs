using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IRoleMotionInteractType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IRoleMotionInteractType_Union)typeId switch
		{
			IRoleMotionInteractType_Union.IRoleMotionInteractType => IRoleMotionInteractTypeVerify.Verify(verifier, tablePos), 
			IRoleMotionInteractType_Union.IPetalGrabRoleMotionInteract => IPetalGrabRoleMotionInteractVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
