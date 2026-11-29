using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TSubScreenModeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TSubScreenMode)typeId switch
		{
			TSubScreenMode.ISubScreenModeAdjust => ISubScreenModeAdjustVerify.Verify(verifier, tablePos), 
			TSubScreenMode.ISubScreenModeExit => ISubScreenModeExitVerify.Verify(verifier, tablePos), 
			TSubScreenMode.ISubScreenModeInit => ISubScreenModeInitVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
