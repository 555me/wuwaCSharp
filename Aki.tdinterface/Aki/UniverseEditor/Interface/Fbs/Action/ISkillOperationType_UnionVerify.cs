using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISkillOperationType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISkillOperationType_Union)typeId switch
		{
			ISkillOperationType_Union.ISkillOperationType => ISkillOperationTypeVerify.Verify(verifier, tablePos), 
			ISkillOperationType_Union.IEnableSkillOperation => IEnableSkillOperationVerify.Verify(verifier, tablePos), 
			ISkillOperationType_Union.IDisableSkillOperation => IDisableSkillOperationVerify.Verify(verifier, tablePos), 
			ISkillOperationType_Union.IDisableSectionalSkillOperation => IDisableSectionalSkillOperationVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
