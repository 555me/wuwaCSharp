using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ITeleportToLatestResetPointType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITeleportToLatestResetPointType_Union)typeId switch
		{
			ITeleportToLatestResetPointType_Union.ITeleportToLatestResetPointType => ITeleportToLatestResetPointTypeVerify.Verify(verifier, tablePos), 
			ITeleportToLatestResetPointType_Union.ITeleportToLatestResetPointDirectly => ITeleportToLatestResetPointDirectlyVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
