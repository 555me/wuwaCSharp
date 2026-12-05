using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISetTeleControlConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISetTeleControlConfig_Union)typeId switch
		{
			ISetTeleControlConfig_Union.ISetTeleControlConfig => ISetTeleControlConfigVerify.Verify(verifier, tablePos), 
			ISetTeleControlConfig_Union.IOpenGravity => IOpenGravityVerify.Verify(verifier, tablePos), 
			ISetTeleControlConfig_Union.ISetResetPosition => ISetResetPositionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
