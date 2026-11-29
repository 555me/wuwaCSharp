using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public static class TOccupationDataVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TOccupationData)typeId switch
		{
			TOccupationData.IAreaOccupationData => IAreaOccupationDataVerify.Verify(verifier, tablePos), 
			TOccupationData.IClosedSegmentOccupationData => IClosedSegmentOccupationDataVerify.Verify(verifier, tablePos), 
			TOccupationData.INpcOccupationData => INpcOccupationDataVerify.Verify(verifier, tablePos), 
			TOccupationData.IScreenResourceOccupationData => IScreenResourceOccupationDataVerify.Verify(verifier, tablePos), 
			TOccupationData.ISeasonRotationOccupationData => ISeasonRotationOccupationDataVerify.Verify(verifier, tablePos), 
			TOccupationData.ISilentAreaOccupationData => ISilentAreaOccupationDataVerify.Verify(verifier, tablePos), 
			TOccupationData.ITimeOccupationData => ITimeOccupationDataVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
