using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TCheckTrapDefenseEventVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TCheckTrapDefenseEvent)typeId switch
		{
			TCheckTrapDefenseEvent.ICheckTrapDefenseBdBuffQualityUp => ICheckTrapDefenseBdBuffQualityUpVerify.Verify(verifier, tablePos), 
			TCheckTrapDefenseEvent.ICheckTrapDefenseEventMonsterKilled => ICheckTrapDefenseEventMonsterKilledVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
