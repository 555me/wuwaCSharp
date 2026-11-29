using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ITeamType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITeamType_Union)typeId switch
		{
			ITeamType_Union.ITeamType => ITeamTypeVerify.Verify(verifier, tablePos), 
			ITeamType_Union.ICurrentTeam => ICurrentTeamVerify.Verify(verifier, tablePos), 
			ITeamType_Union.IBattleTeam => IBattleTeamVerify.Verify(verifier, tablePos), 
			ITeamType_Union.IFlowTeam => IFlowTeamVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
