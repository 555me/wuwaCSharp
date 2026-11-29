using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TControlElementalBoxTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TControlElementalBoxType)typeId switch
		{
			TControlElementalBoxType.IControlElementalBoxCapture => IControlElementalBoxCaptureVerify.Verify(verifier, tablePos), 
			TControlElementalBoxType.IControlElementalBoxReturn => IControlElementalBoxReturnVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
