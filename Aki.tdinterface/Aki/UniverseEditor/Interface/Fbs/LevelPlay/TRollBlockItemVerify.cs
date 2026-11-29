using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public static class TRollBlockItemVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TRollBlockItem)typeId switch
		{
			TRollBlockItem.IRollBlockItemBreakableObstacle => IRollBlockItemBreakableObstacleVerify.Verify(verifier, tablePos), 
			TRollBlockItem.IRollBlockItemLaserEmitter => IRollBlockItemLaserEmitterVerify.Verify(verifier, tablePos), 
			TRollBlockItem.IRollBlockItemQuantumObstacle => IRollBlockItemQuantumObstacleVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
