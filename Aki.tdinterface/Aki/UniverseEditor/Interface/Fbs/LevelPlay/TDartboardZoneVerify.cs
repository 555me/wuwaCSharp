using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public static class TDartboardZoneVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TDartboardZone)typeId switch
		{
			TDartboardZone.ICenterBullZone => ICenterBullZoneVerify.Verify(verifier, tablePos), 
			TDartboardZone.IDoubleScoreZone => IDoubleScoreZoneVerify.Verify(verifier, tablePos), 
			TDartboardZone.IOuterBullZone => IOuterBullZoneVerify.Verify(verifier, tablePos), 
			TDartboardZone.ISingleScoreZone => ISingleScoreZoneVerify.Verify(verifier, tablePos), 
			TDartboardZone.ITripleScoreZone => ITripleScoreZoneVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
