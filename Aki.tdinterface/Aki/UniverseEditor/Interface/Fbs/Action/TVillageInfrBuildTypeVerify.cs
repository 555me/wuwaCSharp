using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TVillageInfrBuildTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TVillageInfrBuildType)typeId switch
		{
			TVillageInfrBuildType.IVillageInfrTreeProcess => IVillageInfrTreeProcessVerify.Verify(verifier, tablePos), 
			TVillageInfrBuildType.IVillageInfrVillageLevel => IVillageInfrVillageLevelVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
