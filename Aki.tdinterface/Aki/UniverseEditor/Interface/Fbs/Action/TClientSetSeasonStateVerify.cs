using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TClientSetSeasonStateVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TClientSetSeasonState)typeId switch
		{
			TClientSetSeasonState.ILoopSeasonChange => ILoopSeasonChangeVerify.Verify(verifier, tablePos), 
			TClientSetSeasonState.ISwitchSeason => ISwitchSeasonVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
