using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public static class IEntityOwnerInfo_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IEntityOwnerInfo_Union)typeId switch
		{
			IEntityOwnerInfo_Union.IEntityOwnerInfo => IEntityOwnerInfoVerify.Verify(verifier, tablePos), 
			IEntityOwnerInfo_Union.IEntityOwnerQuest => IEntityOwnerQuestVerify.Verify(verifier, tablePos), 
			IEntityOwnerInfo_Union.IEntityOwnerLevelPlay => IEntityOwnerLevelPlayVerify.Verify(verifier, tablePos), 
			IEntityOwnerInfo_Union.IEntityOwnerEntity => IEntityOwnerEntityVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
