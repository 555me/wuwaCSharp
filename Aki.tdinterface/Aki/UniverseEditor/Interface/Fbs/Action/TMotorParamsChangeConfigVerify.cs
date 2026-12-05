using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TMotorParamsChangeConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TMotorParamsChangeConfig)typeId switch
		{
			TMotorParamsChangeConfig.IMotorSpeedDownConfig => IMotorSpeedDownConfigVerify.Verify(verifier, tablePos), 
			TMotorParamsChangeConfig.IMotorSpeedUpConfig => IMotorSpeedUpConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
