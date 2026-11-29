using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ITeleportConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITeleportConfig_Union)typeId switch
		{
			ITeleportConfig_Union.ITeleportConfig => ITeleportConfigVerify.Verify(verifier, tablePos), 
			ITeleportConfig_Union.IFixedPos => IFixedPosVerify.Verify(verifier, tablePos), 
			ITeleportConfig_Union.INearestEntity => INearestEntityVerify.Verify(verifier, tablePos), 
			ITeleportConfig_Union.IGravityFlipFixedPos => IGravityFlipFixedPosVerify.Verify(verifier, tablePos), 
			ITeleportConfig_Union.ISafePos => ISafePosVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
