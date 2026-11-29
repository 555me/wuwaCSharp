using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISplineMoveDriveMode_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISplineMoveDriveMode_Union)typeId switch
		{
			ISplineMoveDriveMode_Union.ISplineMoveDriveMode => ISplineMoveDriveModeVerify.Verify(verifier, tablePos), 
			ISplineMoveDriveMode_Union.IInputDrivenMoveDriveMode => IInputDrivenMoveDriveModeVerify.Verify(verifier, tablePos), 
			ISplineMoveDriveMode_Union.IPositionDrivenMoveDriveMode => IPositionDrivenMoveDriveModeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
