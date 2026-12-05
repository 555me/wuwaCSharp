using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IRogueSelectRoomType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IRogueSelectRoomType_Union)typeId switch
		{
			IRogueSelectRoomType_Union.IRogueSelectRoomType => IRogueSelectRoomTypeVerify.Verify(verifier, tablePos), 
			IRogueSelectRoomType_Union.IRogueRoleSelectRoom => IRogueRoleSelectRoomVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
