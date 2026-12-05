using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IGameplayDataPersistence_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IGameplayDataPersistence_Union)typeId switch
		{
			IGameplayDataPersistence_Union.IGameplayDataPersistence => IGameplayDataPersistenceVerify.Verify(verifier, tablePos), 
			IGameplayDataPersistence_Union.IGameplayDataPersistenceTetrisBoardGame => IGameplayDataPersistenceTetrisBoardGameVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
