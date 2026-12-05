using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TClientTeleportConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TClientTeleportConfig)typeId switch
		{
			TClientTeleportConfig.IClientTpRelativeEntityPos => IClientTpRelativeEntityPosVerify.Verify(verifier, tablePos), 
			TClientTeleportConfig.IClientTpToStreamingTargetPoint => IClientTpToStreamingTargetPointVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
