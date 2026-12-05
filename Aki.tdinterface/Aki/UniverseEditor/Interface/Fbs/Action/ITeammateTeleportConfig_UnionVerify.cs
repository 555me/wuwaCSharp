using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ITeammateTeleportConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITeammateTeleportConfig_Union)typeId switch
		{
			ITeammateTeleportConfig_Union.ITeammateTeleportConfig => ITeammateTeleportConfigVerify.Verify(verifier, tablePos), 
			ITeammateTeleportConfig_Union.ITelePortAfterTimeOut => ITelePortAfterTimeOutVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
