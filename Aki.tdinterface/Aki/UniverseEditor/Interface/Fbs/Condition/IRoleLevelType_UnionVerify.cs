using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class IRoleLevelType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IRoleLevelType_Union)typeId switch
		{
			IRoleLevelType_Union.IRoleLevelType => IRoleLevelTypeVerify.Verify(verifier, tablePos), 
			IRoleLevelType_Union.ISpecifyRoleLevel => ISpecifyRoleLevelVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
