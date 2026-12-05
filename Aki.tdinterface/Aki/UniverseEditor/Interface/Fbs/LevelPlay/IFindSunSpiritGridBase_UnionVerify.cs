using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public static class IFindSunSpiritGridBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IFindSunSpiritGridBase_Union)typeId switch
		{
			IFindSunSpiritGridBase_Union.IFindSunSpiritGridBase => IFindSunSpiritGridBaseVerify.Verify(verifier, tablePos), 
			IFindSunSpiritGridBase_Union.IFindSunSpiritGridEmpty => IFindSunSpiritGridEmptyVerify.Verify(verifier, tablePos), 
			IFindSunSpiritGridBase_Union.IFindSunSpiritGridNormalFloor => IFindSunSpiritGridNormalFloorVerify.Verify(verifier, tablePos), 
			IFindSunSpiritGridBase_Union.IFindSunSpiritGridMutableFloor => IFindSunSpiritGridMutableFloorVerify.Verify(verifier, tablePos), 
			IFindSunSpiritGridBase_Union.IFindSunSpiritGridBeginFloor => IFindSunSpiritGridBeginFloorVerify.Verify(verifier, tablePos), 
			IFindSunSpiritGridBase_Union.IFindSunSpiritGridEndFloor => IFindSunSpiritGridEndFloorVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
