using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IFoxJumpInteractPointRelationType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IFoxJumpInteractPointRelationType_Union)typeId switch
		{
			IFoxJumpInteractPointRelationType_Union.IFoxJumpInteractPointRelationType => IFoxJumpInteractPointRelationTypeVerify.Verify(verifier, tablePos), 
			IFoxJumpInteractPointRelationType_Union.IFoxJumpPositionOnThisEntity => IFoxJumpPositionOnThisEntityVerify.Verify(verifier, tablePos), 
			IFoxJumpInteractPointRelationType_Union.IFoxJumpPositionOnPathDrivenSpawnedActor => IFoxJumpPositionOnPathDrivenSpawnedActorVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
