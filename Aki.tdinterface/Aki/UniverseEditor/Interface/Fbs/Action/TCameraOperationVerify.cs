using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TCameraOperationVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TCameraOperation)typeId switch
		{
			TCameraOperation.IDisableCameraOperation => IDisableCameraOperationVerify.Verify(verifier, tablePos), 
			TCameraOperation.IEnableCameraOperation => IEnableCameraOperationVerify.Verify(verifier, tablePos), 
			TCameraOperation.IEnableSectionalCameraOperation => IEnableSectionalCameraOperationVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
