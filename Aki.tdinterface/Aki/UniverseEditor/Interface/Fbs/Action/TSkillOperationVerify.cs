using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TSkillOperationVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TSkillOperation)typeId switch
		{
			TSkillOperation.IDisableSectionalSkillOperation => IDisableSectionalSkillOperationVerify.Verify(verifier, tablePos), 
			TSkillOperation.IDisableSkillOperation => IDisableSkillOperationVerify.Verify(verifier, tablePos), 
			TSkillOperation.IEnableSkillOperation => IEnableSkillOperationVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
