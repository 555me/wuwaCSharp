using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public static class ITimeDisplayParams_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITimeDisplayParams_Union)typeId switch
		{
			ITimeDisplayParams_Union.ITimeDisplayParams => ITimeDisplayParamsVerify.Verify(verifier, tablePos), 
			ITimeDisplayParams_Union.ITimeDisplayParamsConstant => ITimeDisplayParamsConstantVerify.Verify(verifier, tablePos), 
			ITimeDisplayParams_Union.ITimeDisplayParamsVar => ITimeDisplayParamsVarVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
