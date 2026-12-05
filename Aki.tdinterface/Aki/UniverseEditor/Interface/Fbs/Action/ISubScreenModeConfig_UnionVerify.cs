using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISubScreenModeConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISubScreenModeConfig_Union)typeId switch
		{
			ISubScreenModeConfig_Union.ISubScreenModeConfig => ISubScreenModeConfigVerify.Verify(verifier, tablePos), 
			ISubScreenModeConfig_Union.ISubScreenModeInit => ISubScreenModeInitVerify.Verify(verifier, tablePos), 
			ISubScreenModeConfig_Union.ISubScreenModeAdjust => ISubScreenModeAdjustVerify.Verify(verifier, tablePos), 
			ISubScreenModeConfig_Union.ISubScreenModeExit => ISubScreenModeExitVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
