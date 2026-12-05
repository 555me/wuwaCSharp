using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public static class ILoopTeleportClientLogicItemBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ILoopTeleportClientLogicItemBase_Union)typeId switch
		{
			ILoopTeleportClientLogicItemBase_Union.ILoopTeleportClientLogicItemBase => ILoopTeleportClientLogicItemBaseVerify.Verify(verifier, tablePos), 
			ILoopTeleportClientLogicItemBase_Union.ILoopTeleportClientPlayEffectLogic => ILoopTeleportClientPlayEffectLogicVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
