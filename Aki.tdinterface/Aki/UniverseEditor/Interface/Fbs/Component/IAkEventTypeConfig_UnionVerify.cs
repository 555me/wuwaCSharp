using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IAkEventTypeConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IAkEventTypeConfig_Union)typeId switch
		{
			IAkEventTypeConfig_Union.IAkEventTypeConfig => IAkEventTypeConfigVerify.Verify(verifier, tablePos), 
			IAkEventTypeConfig_Union.IPointAkEvent => IPointAkEventVerify.Verify(verifier, tablePos), 
			IAkEventTypeConfig_Union.IBoxAkEvent => IBoxAkEventVerify.Verify(verifier, tablePos), 
			IAkEventTypeConfig_Union.IDefaultAkEvent => IDefaultAkEventVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
