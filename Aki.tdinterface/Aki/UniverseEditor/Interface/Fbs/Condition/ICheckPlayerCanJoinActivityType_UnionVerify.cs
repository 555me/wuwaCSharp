using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class ICheckPlayerCanJoinActivityType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ICheckPlayerCanJoinActivityType_Union)typeId switch
		{
			ICheckPlayerCanJoinActivityType_Union.ICheckPlayerCanJoinActivityType => ICheckPlayerCanJoinActivityTypeVerify.Verify(verifier, tablePos), 
			ICheckPlayerCanJoinActivityType_Union.ICheckPlayerCanJoinRogue => ICheckPlayerCanJoinRogueVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
