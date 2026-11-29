using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TFoxJumpInteractPointRelationTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TFoxJumpInteractPointRelationType)typeId switch
		{
			TFoxJumpInteractPointRelationType.IFoxJumpPositionOnPathDrivenSpawnedActor => IFoxJumpPositionOnPathDrivenSpawnedActorVerify.Verify(verifier, tablePos), 
			TFoxJumpInteractPointRelationType.IFoxJumpPositionOnThisEntity => IFoxJumpPositionOnThisEntityVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
