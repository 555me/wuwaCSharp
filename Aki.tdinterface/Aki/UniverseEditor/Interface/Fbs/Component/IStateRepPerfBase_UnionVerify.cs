using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IStateRepPerfBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IStateRepPerfBase_Union)typeId switch
		{
			IStateRepPerfBase_Union.IStateRepPerfBase => IStateRepPerfBaseVerify.Verify(verifier, tablePos), 
			IStateRepPerfBase_Union.IStateRepPerfSkillId => IStateRepPerfSkillIdVerify.Verify(verifier, tablePos), 
			IStateRepPerfBase_Union.IStateRepPerfMontagePath => IStateRepPerfMontagePathVerify.Verify(verifier, tablePos), 
			IStateRepPerfBase_Union.IStateRepPerfEffects => IStateRepPerfEffectsVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
