using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ISpwanMonsterMode_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISpwanMonsterMode_Union)typeId switch
		{
			ISpwanMonsterMode_Union.ISpwanMonsterMode => ISpwanMonsterModeVerify.Verify(verifier, tablePos), 
			ISpwanMonsterMode_Union.ISpawnMonsterConstraintAnnularSector => ISpawnMonsterConstraintAnnularSectorVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
