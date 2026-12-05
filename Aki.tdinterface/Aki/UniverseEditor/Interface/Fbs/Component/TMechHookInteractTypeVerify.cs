using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TMechHookInteractTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TMechHookInteractType)typeId switch
		{
			TMechHookInteractType.IMechBurrowHookInteract => IMechBurrowHookInteractVerify.Verify(verifier, tablePos), 
			TMechHookInteractType.IMechFixedPointHookInteract => IMechFixedPointHookInteractVerify.Verify(verifier, tablePos), 
			TMechHookInteractType.IMechPullHookInteract => IMechPullHookInteractVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
