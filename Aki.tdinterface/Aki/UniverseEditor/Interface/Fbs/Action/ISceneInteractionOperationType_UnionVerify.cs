using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISceneInteractionOperationType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISceneInteractionOperationType_Union)typeId switch
		{
			ISceneInteractionOperationType_Union.ISceneInteractionOperationType => ISceneInteractionOperationTypeVerify.Verify(verifier, tablePos), 
			ISceneInteractionOperationType_Union.IEnableSceneInteractionOperation => IEnableSceneInteractionOperationVerify.Verify(verifier, tablePos), 
			ISceneInteractionOperationType_Union.IDisableSceneInteractionOperation => IDisableSceneInteractionOperationVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
