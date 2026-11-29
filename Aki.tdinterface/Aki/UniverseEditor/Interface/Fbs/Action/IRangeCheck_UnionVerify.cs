using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IRangeCheck_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IRangeCheck_Union)typeId switch
		{
			IRangeCheck_Union.IRangeCheck => IRangeCheckVerify.Verify(verifier, tablePos), 
			IRangeCheck_Union.IConeRangeCheck => IConeRangeCheckVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
