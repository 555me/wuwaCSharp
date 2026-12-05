using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class TCheckTargetVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TCheckTarget)typeId switch
		{
			TCheckTarget.ICheckOnlinePlayer => ICheckOnlinePlayerVerify.Verify(verifier, tablePos), 
			TCheckTarget.ICheckTargetEntity => ICheckTargetEntityVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
