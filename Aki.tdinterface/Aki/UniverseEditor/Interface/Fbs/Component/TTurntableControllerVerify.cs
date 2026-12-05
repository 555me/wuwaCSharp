using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TTurntableControllerVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TTurntableController)typeId switch
		{
			TTurntableController.IFixedAngleTurntable => IFixedAngleTurntableVerify.Verify(verifier, tablePos), 
			TTurntableController.IFreeAngleTurntable => IFreeAngleTurntableVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
