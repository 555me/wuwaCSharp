using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public static class TRangeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TRange)typeId switch
		{
			TRange.IBoxRange => IBoxRangeVerify.Verify(verifier, tablePos), 
			TRange.ICircleRange => ICircleRangeVerify.Verify(verifier, tablePos), 
			TRange.ICylinder => ICylinderVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
