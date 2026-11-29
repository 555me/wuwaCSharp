using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TTeleportConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TTeleportConfig)typeId switch
		{
			TTeleportConfig.IFixedPos => IFixedPosVerify.Verify(verifier, tablePos), 
			TTeleportConfig.IGravityFlipFixedPos => IGravityFlipFixedPosVerify.Verify(verifier, tablePos), 
			TTeleportConfig.INearestEntity => INearestEntityVerify.Verify(verifier, tablePos), 
			TTeleportConfig.ISafePos => ISafePosVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
