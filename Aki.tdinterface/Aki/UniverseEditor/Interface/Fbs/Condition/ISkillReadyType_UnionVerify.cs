using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class ISkillReadyType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISkillReadyType_Union)typeId switch
		{
			ISkillReadyType_Union.ISkillReadyType => ISkillReadyTypeVerify.Verify(verifier, tablePos), 
			ISkillReadyType_Union.IUltimateSkillReady => IUltimateSkillReadyVerify.Verify(verifier, tablePos), 
			ISkillReadyType_Union.IESkillReady => IESkillReadyVerify.Verify(verifier, tablePos), 
			ISkillReadyType_Union.IVisionSkillReady => IVisionSkillReadyVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
