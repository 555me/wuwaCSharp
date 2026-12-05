using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IDungeonEventType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IDungeonEventType_Union)typeId switch
		{
			IDungeonEventType_Union.IDungeonEventType => IDungeonEventTypeVerify.Verify(verifier, tablePos), 
			IDungeonEventType_Union.IRecordTimeStampType => IRecordTimeStampTypeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
