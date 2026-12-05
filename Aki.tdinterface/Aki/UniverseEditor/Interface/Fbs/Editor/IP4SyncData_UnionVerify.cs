using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public static class IP4SyncData_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IP4SyncData_Union)typeId switch
		{
			IP4SyncData_Union.IP4SyncData => IP4SyncDataVerify.Verify(verifier, tablePos), 
			IP4SyncData_Union.IEditorSaviorSyncData => IEditorSaviorSyncDataVerify.Verify(verifier, tablePos), 
			IP4SyncData_Union.IUgsSyncData => IUgsSyncDataVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
