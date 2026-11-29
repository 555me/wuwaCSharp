using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IPathDrivenActorSpawnBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPathDrivenActorSpawnBase_Union)typeId switch
		{
			IPathDrivenActorSpawnBase_Union.IPathDrivenActorSpawnBase => IPathDrivenActorSpawnBaseVerify.Verify(verifier, tablePos), 
			IPathDrivenActorSpawnBase_Union.IIntervalSplineSpawn => IIntervalSplineSpawnVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
