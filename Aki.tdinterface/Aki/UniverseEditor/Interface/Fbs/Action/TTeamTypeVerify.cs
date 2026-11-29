using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TTeamTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TTeamType)typeId switch
		{
			TTeamType.IBattleTeam => IBattleTeamVerify.Verify(verifier, tablePos), 
			TTeamType.ICurrentTeam => ICurrentTeamVerify.Verify(verifier, tablePos), 
			TTeamType.IFlowTeam => IFlowTeamVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
