using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TSceneInteractionOperationVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TSceneInteractionOperation)typeId switch
		{
			TSceneInteractionOperation.IDisableSceneInteractionOperation => IDisableSceneInteractionOperationVerify.Verify(verifier, tablePos), 
			TSceneInteractionOperation.IEnableSceneInteractionOperation => IEnableSceneInteractionOperationVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
