using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IMotorParamsChangeConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IMotorParamsChangeConfig_Union)typeId switch
		{
			IMotorParamsChangeConfig_Union.IMotorParamsChangeConfig => IMotorParamsChangeConfigVerify.Verify(verifier, tablePos), 
			IMotorParamsChangeConfig_Union.IMotorSpeedUpConfig => IMotorSpeedUpConfigVerify.Verify(verifier, tablePos), 
			IMotorParamsChangeConfig_Union.IMotorSpeedDownConfig => IMotorSpeedDownConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
