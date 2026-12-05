using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public static class TEntityOwnerVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TEntityOwner)typeId switch
		{
			TEntityOwner.IEntityOwnerEntity => IEntityOwnerEntityVerify.Verify(verifier, tablePos), 
			TEntityOwner.IEntityOwnerLevelPlay => IEntityOwnerLevelPlayVerify.Verify(verifier, tablePos), 
			TEntityOwner.IEntityOwnerQuest => IEntityOwnerQuestVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
