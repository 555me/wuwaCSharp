using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ICameraOperationType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ICameraOperationType_Union)typeId switch
		{
			ICameraOperationType_Union.ICameraOperationType => ICameraOperationTypeVerify.Verify(verifier, tablePos), 
			ICameraOperationType_Union.IEnableCameraOperation => IEnableCameraOperationVerify.Verify(verifier, tablePos), 
			ICameraOperationType_Union.IEnableSectionalCameraOperation => IEnableSectionalCameraOperationVerify.Verify(verifier, tablePos), 
			ICameraOperationType_Union.IDisableCameraOperation => IDisableCameraOperationVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
