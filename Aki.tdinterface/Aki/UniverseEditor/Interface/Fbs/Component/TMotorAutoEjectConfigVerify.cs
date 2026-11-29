using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TMotorAutoEjectConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TMotorAutoEjectConfig)typeId switch
		{
			TMotorAutoEjectConfig.IMotorAutoEjectNextHookConfig => IMotorAutoEjectNextHookConfigVerify.Verify(verifier, tablePos), 
			TMotorAutoEjectConfig.IMotorAutoEjectPositionEntityConfig => IMotorAutoEjectPositionEntityConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
