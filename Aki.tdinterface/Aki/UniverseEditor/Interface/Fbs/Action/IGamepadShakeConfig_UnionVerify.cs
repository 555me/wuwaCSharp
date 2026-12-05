using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IGamepadShakeConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IGamepadShakeConfig_Union)typeId switch
		{
			IGamepadShakeConfig_Union.IGamepadShakeConfig => IGamepadShakeConfigVerify.Verify(verifier, tablePos), 
			IGamepadShakeConfig_Union.IOnetimeGamepadShake => IOnetimeGamepadShakeVerify.Verify(verifier, tablePos), 
			IGamepadShakeConfig_Union.IContinualGamepadShake => IContinualGamepadShakeVerify.Verify(verifier, tablePos), 
			IGamepadShakeConfig_Union.IAttenuatedGamepadShake => IAttenuatedGamepadShakeVerify.Verify(verifier, tablePos), 
			IGamepadShakeConfig_Union.IMp4GamepadShake => IMp4GamepadShakeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
