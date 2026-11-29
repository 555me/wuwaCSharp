using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IClientTeleportConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IClientTeleportConfig_Union)typeId switch
		{
			IClientTeleportConfig_Union.IClientTeleportConfig => IClientTeleportConfigVerify.Verify(verifier, tablePos), 
			IClientTeleportConfig_Union.IClientTpRelativeEntityPos => IClientTpRelativeEntityPosVerify.Verify(verifier, tablePos), 
			IClientTeleportConfig_Union.IClientTpToStreamingTargetPoint => IClientTpToStreamingTargetPointVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
