using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public static class ICheckpointDisplay_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ICheckpointDisplay_Union)typeId switch
		{
			ICheckpointDisplay_Union.ICheckpointDisplay => ICheckpointDisplayVerify.Verify(verifier, tablePos), 
			ICheckpointDisplay_Union.ICheckpointDisplayRole => ICheckpointDisplayRoleVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
