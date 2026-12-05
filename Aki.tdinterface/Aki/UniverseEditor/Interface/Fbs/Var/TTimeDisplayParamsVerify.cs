using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public static class TTimeDisplayParamsVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TTimeDisplayParams)typeId switch
		{
			TTimeDisplayParams.ITimeDisplayParamsConstant => ITimeDisplayParamsConstantVerify.Verify(verifier, tablePos), 
			TTimeDisplayParams.ITimeDisplayParamsVar => ITimeDisplayParamsVarVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
