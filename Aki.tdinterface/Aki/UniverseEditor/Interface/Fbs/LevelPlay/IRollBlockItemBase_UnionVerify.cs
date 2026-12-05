using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public static class IRollBlockItemBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IRollBlockItemBase_Union)typeId switch
		{
			IRollBlockItemBase_Union.IRollBlockItemBase => IRollBlockItemBaseVerify.Verify(verifier, tablePos), 
			IRollBlockItemBase_Union.IRollBlockItemBreakableObstacle => IRollBlockItemBreakableObstacleVerify.Verify(verifier, tablePos), 
			IRollBlockItemBase_Union.IRollBlockItemQuantumObstacle => IRollBlockItemQuantumObstacleVerify.Verify(verifier, tablePos), 
			IRollBlockItemBase_Union.IRollBlockItemLaserEmitter => IRollBlockItemLaserEmitterVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
