using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class ICheckTargetType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ICheckTargetType_Union)typeId switch
		{
			ICheckTargetType_Union.ICheckTargetType => ICheckTargetTypeVerify.Verify(verifier, tablePos), 
			ICheckTargetType_Union.IAllPlayerType => IAllPlayerTypeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
