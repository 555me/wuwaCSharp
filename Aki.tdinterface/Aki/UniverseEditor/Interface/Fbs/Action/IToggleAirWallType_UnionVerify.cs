using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IToggleAirWallType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IToggleAirWallType_Union)typeId switch
		{
			IToggleAirWallType_Union.IToggleAirWallType => IToggleAirWallTypeVerify.Verify(verifier, tablePos), 
			IToggleAirWallType_Union.IOpenAirWall => IOpenAirWallVerify.Verify(verifier, tablePos), 
			IToggleAirWallType_Union.ICloseAirWall => ICloseAirWallVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
