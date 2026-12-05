using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class ITargetAttribute_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITargetAttribute_Union)typeId switch
		{
			ITargetAttribute_Union.ITargetAttribute => ITargetAttributeVerify.Verify(verifier, tablePos), 
			ITargetAttribute_Union.IPlayerAttribute => IPlayerAttributeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
