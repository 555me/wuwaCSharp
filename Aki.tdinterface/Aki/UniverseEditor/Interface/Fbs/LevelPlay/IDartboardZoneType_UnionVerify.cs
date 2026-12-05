using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public static class IDartboardZoneType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IDartboardZoneType_Union)typeId switch
		{
			IDartboardZoneType_Union.IDartboardZoneType => IDartboardZoneTypeVerify.Verify(verifier, tablePos), 
			IDartboardZoneType_Union.ICenterBullZone => ICenterBullZoneVerify.Verify(verifier, tablePos), 
			IDartboardZoneType_Union.IOuterBullZone => IOuterBullZoneVerify.Verify(verifier, tablePos), 
			IDartboardZoneType_Union.ISingleScoreZone => ISingleScoreZoneVerify.Verify(verifier, tablePos), 
			IDartboardZoneType_Union.IDoubleScoreZone => IDoubleScoreZoneVerify.Verify(verifier, tablePos), 
			IDartboardZoneType_Union.ITripleScoreZone => ITripleScoreZoneVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
