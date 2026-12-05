using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TMoveDriveModeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TMoveDriveMode)typeId switch
		{
			TMoveDriveMode.IInputDrivenMoveDriveMode => IInputDrivenMoveDriveModeVerify.Verify(verifier, tablePos), 
			TMoveDriveMode.IPositionDrivenMoveDriveMode => IPositionDrivenMoveDriveModeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
