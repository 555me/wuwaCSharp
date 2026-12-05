using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TToggleAirWallVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TToggleAirWall)typeId switch
		{
			TToggleAirWall.ICloseAirWall => ICloseAirWallVerify.Verify(verifier, tablePos), 
			TToggleAirWall.IOpenAirWall => IOpenAirWallVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
