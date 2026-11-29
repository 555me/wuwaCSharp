using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public static class ILoopTeleportClientPlayEffectBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ILoopTeleportClientPlayEffectBase_Union)typeId switch
		{
			ILoopTeleportClientPlayEffectBase_Union.ILoopTeleportClientPlayEffectBase => ILoopTeleportClientPlayEffectBaseVerify.Verify(verifier, tablePos), 
			ILoopTeleportClientPlayEffectBase_Union.ILoopTeleportClientScreenEffect => ILoopTeleportClientScreenEffectVerify.Verify(verifier, tablePos), 
			ILoopTeleportClientPlayEffectBase_Union.ILoopTeleportClientMpcEffect => ILoopTeleportClientMpcEffectVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
