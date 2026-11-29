using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class ICheckTrapDefenseEventBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ICheckTrapDefenseEventBase_Union)typeId switch
		{
			ICheckTrapDefenseEventBase_Union.ICheckTrapDefenseEventBase => ICheckTrapDefenseEventBaseVerify.Verify(verifier, tablePos), 
			ICheckTrapDefenseEventBase_Union.ICheckTrapDefenseEventMonsterKilled => ICheckTrapDefenseEventMonsterKilledVerify.Verify(verifier, tablePos), 
			ICheckTrapDefenseEventBase_Union.ICheckTrapDefenseBdBuffQualityUp => ICheckTrapDefenseBdBuffQualityUpVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
