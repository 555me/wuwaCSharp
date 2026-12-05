using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IAirWallSpawnStyle_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IAirWallSpawnStyle_Union)typeId switch
		{
			IAirWallSpawnStyle_Union.IAirWallSpawnStyle => IAirWallSpawnStyleVerify.Verify(verifier, tablePos), 
			IAirWallSpawnStyle_Union.IAirWallAlongSplineStyle => IAirWallAlongSplineStyleVerify.Verify(verifier, tablePos), 
			IAirWallSpawnStyle_Union.IAirWallBothSidesStyle => IAirWallBothSidesStyleVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
