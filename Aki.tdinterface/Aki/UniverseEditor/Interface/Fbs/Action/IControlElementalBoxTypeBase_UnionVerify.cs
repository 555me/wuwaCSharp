using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IControlElementalBoxTypeBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IControlElementalBoxTypeBase_Union)typeId switch
		{
			IControlElementalBoxTypeBase_Union.IControlElementalBoxTypeBase => IControlElementalBoxTypeBaseVerify.Verify(verifier, tablePos), 
			IControlElementalBoxTypeBase_Union.IControlElementalBoxCapture => IControlElementalBoxCaptureVerify.Verify(verifier, tablePos), 
			IControlElementalBoxTypeBase_Union.IControlElementalBoxReturn => IControlElementalBoxReturnVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
