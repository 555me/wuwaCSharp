using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IClientSetSeasonStateConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IClientSetSeasonStateConfig_Union)typeId switch
		{
			IClientSetSeasonStateConfig_Union.IClientSetSeasonStateConfig => IClientSetSeasonStateConfigVerify.Verify(verifier, tablePos), 
			IClientSetSeasonStateConfig_Union.ISwitchSeason => ISwitchSeasonVerify.Verify(verifier, tablePos), 
			IClientSetSeasonStateConfig_Union.ILoopSeasonChange => ILoopSeasonChangeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
