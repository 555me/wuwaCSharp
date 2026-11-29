using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class ISkillUseType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISkillUseType_Union)typeId switch
		{
			ISkillUseType_Union.ISkillUseType => ISkillUseTypeVerify.Verify(verifier, tablePos), 
			ISkillUseType_Union.ISkillUseTypeRoleSkill => ISkillUseTypeRoleSkillVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
