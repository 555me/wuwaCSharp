using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public static class IRange_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IRange_Union)typeId switch
		{
			IRange_Union.IRange => IRangeVerify.Verify(verifier, tablePos), 
			IRange_Union.ICircleRange => ICircleRangeVerify.Verify(verifier, tablePos), 
			IRange_Union.IBoxRange => IBoxRangeVerify.Verify(verifier, tablePos), 
			IRange_Union.ICylinder => ICylinderVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
