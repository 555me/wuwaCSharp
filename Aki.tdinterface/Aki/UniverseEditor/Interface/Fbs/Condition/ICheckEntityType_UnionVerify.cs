using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class ICheckEntityType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ICheckEntityType_Union)typeId switch
		{
			ICheckEntityType_Union.ICheckEntityType => ICheckEntityTypeVerify.Verify(verifier, tablePos), 
			ICheckEntityType_Union.ICheckOnlinePlayer => ICheckOnlinePlayerVerify.Verify(verifier, tablePos), 
			ICheckEntityType_Union.ICheckTargetEntity => ICheckTargetEntityVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
