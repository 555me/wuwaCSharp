using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TAirWallSpawnStyleVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TAirWallSpawnStyle)typeId switch
		{
			TAirWallSpawnStyle.IAirWallAlongSplineStyle => IAirWallAlongSplineStyleVerify.Verify(verifier, tablePos), 
			TAirWallSpawnStyle.IAirWallBothSidesStyle => IAirWallBothSidesStyleVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
