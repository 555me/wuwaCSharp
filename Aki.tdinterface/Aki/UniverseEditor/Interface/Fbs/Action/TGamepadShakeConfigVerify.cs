using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TGamepadShakeConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TGamepadShakeConfig)typeId switch
		{
			TGamepadShakeConfig.IAttenuatedGamepadShake => IAttenuatedGamepadShakeVerify.Verify(verifier, tablePos), 
			TGamepadShakeConfig.IContinualGamepadShake => IContinualGamepadShakeVerify.Verify(verifier, tablePos), 
			TGamepadShakeConfig.IMp4GamepadShake => IMp4GamepadShakeVerify.Verify(verifier, tablePos), 
			TGamepadShakeConfig.IOnetimeGamepadShake => IOnetimeGamepadShakeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
