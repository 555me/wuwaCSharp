using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IMotorAutoEjectConfigBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IMotorAutoEjectConfigBase_Union)typeId switch
		{
			IMotorAutoEjectConfigBase_Union.IMotorAutoEjectConfigBase => IMotorAutoEjectConfigBaseVerify.Verify(verifier, tablePos), 
			IMotorAutoEjectConfigBase_Union.IMotorAutoEjectNextHookConfig => IMotorAutoEjectNextHookConfigVerify.Verify(verifier, tablePos), 
			IMotorAutoEjectConfigBase_Union.IMotorAutoEjectPositionEntityConfig => IMotorAutoEjectPositionEntityConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
