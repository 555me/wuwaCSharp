using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public static class TFindSunSpiritGridVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TFindSunSpiritGrid)typeId switch
		{
			TFindSunSpiritGrid.IFindSunSpiritGridBeginFloor => IFindSunSpiritGridBeginFloorVerify.Verify(verifier, tablePos), 
			TFindSunSpiritGrid.IFindSunSpiritGridEmpty => IFindSunSpiritGridEmptyVerify.Verify(verifier, tablePos), 
			TFindSunSpiritGrid.IFindSunSpiritGridEndFloor => IFindSunSpiritGridEndFloorVerify.Verify(verifier, tablePos), 
			TFindSunSpiritGrid.IFindSunSpiritGridMutableFloor => IFindSunSpiritGridMutableFloorVerify.Verify(verifier, tablePos), 
			TFindSunSpiritGrid.IFindSunSpiritGridNormalFloor => IFindSunSpiritGridNormalFloorVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
