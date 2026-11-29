using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public static class ITargetType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITargetType_Union)typeId switch
		{
			ITargetType_Union.ITargetType => ITargetTypeVerify.Verify(verifier, tablePos), 
			ITargetType_Union.ITargetPlay => ITargetPlayVerify.Verify(verifier, tablePos), 
			ITargetType_Union.ITargetLevelEntity => ITargetLevelEntityVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
