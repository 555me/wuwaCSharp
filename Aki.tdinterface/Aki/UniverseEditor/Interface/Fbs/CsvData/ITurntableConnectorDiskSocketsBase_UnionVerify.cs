using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public static class ITurntableConnectorDiskSocketsBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITurntableConnectorDiskSocketsBase_Union)typeId switch
		{
			ITurntableConnectorDiskSocketsBase_Union.ITurntableConnectorDiskSocketsBase => ITurntableConnectorDiskSocketsBaseVerify.Verify(verifier, tablePos), 
			ITurntableConnectorDiskSocketsBase_Union.ITurntableConnectorNormalDiskSockets => ITurntableConnectorNormalDiskSocketsVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
