using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IMechHookInteractType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IMechHookInteractType_Union)typeId switch
		{
			IMechHookInteractType_Union.IMechHookInteractType => IMechHookInteractTypeVerify.Verify(verifier, tablePos), 
			IMechHookInteractType_Union.IMechBurrowHookInteract => IMechBurrowHookInteractVerify.Verify(verifier, tablePos), 
			IMechHookInteractType_Union.IMechFixedPointHookInteract => IMechFixedPointHookInteractVerify.Verify(verifier, tablePos), 
			IMechHookInteractType_Union.IMechPullHookInteract => IMechPullHookInteractVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
