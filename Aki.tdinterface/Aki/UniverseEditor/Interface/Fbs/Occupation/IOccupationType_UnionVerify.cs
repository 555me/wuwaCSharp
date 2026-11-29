using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public static class IOccupationType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IOccupationType_Union)typeId switch
		{
			IOccupationType_Union.IOccupationType => IOccupationTypeVerify.Verify(verifier, tablePos), 
			IOccupationType_Union.INpcOccupationData => INpcOccupationDataVerify.Verify(verifier, tablePos), 
			IOccupationType_Union.IAreaOccupationData => IAreaOccupationDataVerify.Verify(verifier, tablePos), 
			IOccupationType_Union.ISilentAreaOccupationData => ISilentAreaOccupationDataVerify.Verify(verifier, tablePos), 
			IOccupationType_Union.IScreenResourceOccupationData => IScreenResourceOccupationDataVerify.Verify(verifier, tablePos), 
			IOccupationType_Union.ITimeOccupationData => ITimeOccupationDataVerify.Verify(verifier, tablePos), 
			IOccupationType_Union.IClosedSegmentOccupationData => IClosedSegmentOccupationDataVerify.Verify(verifier, tablePos), 
			IOccupationType_Union.ISeasonRotationOccupationData => ISeasonRotationOccupationDataVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
