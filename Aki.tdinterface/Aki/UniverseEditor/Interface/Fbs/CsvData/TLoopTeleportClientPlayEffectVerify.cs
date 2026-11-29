using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public static class TLoopTeleportClientPlayEffectVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TLoopTeleportClientPlayEffect)typeId switch
		{
			TLoopTeleportClientPlayEffect.ILoopTeleportClientMpcEffect => ILoopTeleportClientMpcEffectVerify.Verify(verifier, tablePos), 
			TLoopTeleportClientPlayEffect.ILoopTeleportClientScreenEffect => ILoopTeleportClientScreenEffectVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
