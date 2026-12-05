using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IVillageInfrBuildOption_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IVillageInfrBuildOption_Union)typeId switch
		{
			IVillageInfrBuildOption_Union.IVillageInfrBuildOption => IVillageInfrBuildOptionVerify.Verify(verifier, tablePos), 
			IVillageInfrBuildOption_Union.IVillageInfrVillageLevel => IVillageInfrVillageLevelVerify.Verify(verifier, tablePos), 
			IVillageInfrBuildOption_Union.IVillageInfrTreeProcess => IVillageInfrTreeProcessVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
