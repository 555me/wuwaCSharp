using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TSetTeleControlConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TSetTeleControlConfig)typeId switch
		{
			TSetTeleControlConfig.IOpenGravity => IOpenGravityVerify.Verify(verifier, tablePos), 
			TSetTeleControlConfig.ISetResetPosition => ISetResetPositionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
