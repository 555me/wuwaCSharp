using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IAirWallSpawnMode_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IAirWallSpawnMode_Union)typeId switch
		{
			IAirWallSpawnMode_Union.IAirWallSpawnMode => IAirWallSpawnModeVerify.Verify(verifier, tablePos), 
			IAirWallSpawnMode_Union.IAirWallWholeSpawnMode => IAirWallWholeSpawnModeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
