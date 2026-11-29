using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class TSkillReadyOptionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TSkillReadyOption)typeId switch
		{
			TSkillReadyOption.IESkillReady => IESkillReadyVerify.Verify(verifier, tablePos), 
			TSkillReadyOption.IUltimateSkillReady => IUltimateSkillReadyVerify.Verify(verifier, tablePos), 
			TSkillReadyOption.IVisionSkillReady => IVisionSkillReadyVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
