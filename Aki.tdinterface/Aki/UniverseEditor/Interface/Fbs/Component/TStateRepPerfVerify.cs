using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TStateRepPerfVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TStateRepPerf)typeId switch
		{
			TStateRepPerf.IStateRepPerfEffects => IStateRepPerfEffectsVerify.Verify(verifier, tablePos), 
			TStateRepPerf.IStateRepPerfMontagePath => IStateRepPerfMontagePathVerify.Verify(verifier, tablePos), 
			TStateRepPerf.IStateRepPerfSkillId => IStateRepPerfSkillIdVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
