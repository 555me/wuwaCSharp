using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public static class IScoreDisplayParams_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IScoreDisplayParams_Union)typeId switch
		{
			IScoreDisplayParams_Union.IScoreDisplayParams => IScoreDisplayParamsVerify.Verify(verifier, tablePos), 
			IScoreDisplayParams_Union.IScoreDisplayParamsVar => IScoreDisplayParamsVarVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
