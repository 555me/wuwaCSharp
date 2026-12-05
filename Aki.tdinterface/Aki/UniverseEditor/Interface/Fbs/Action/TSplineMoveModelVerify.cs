using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TSplineMoveModelVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TSplineMoveModel)typeId switch
		{
			TSplineMoveModel.ICloseSplineMove => ICloseSplineMoveVerify.Verify(verifier, tablePos), 
			TSplineMoveModel.IOpenSplineMove => IOpenSplineMoveVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
