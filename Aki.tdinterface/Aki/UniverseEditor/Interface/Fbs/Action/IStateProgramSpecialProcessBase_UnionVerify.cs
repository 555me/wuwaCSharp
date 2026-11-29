using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IStateProgramSpecialProcessBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IStateProgramSpecialProcessBase_Union)typeId switch
		{
			IStateProgramSpecialProcessBase_Union.IStateProgramSpecialProcessBase => IStateProgramSpecialProcessBaseVerify.Verify(verifier, tablePos), 
			IStateProgramSpecialProcessBase_Union.IStateProgramSpecialProcessChangeTeamOptimization => IStateProgramSpecialProcessChangeTeamOptimizationVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
