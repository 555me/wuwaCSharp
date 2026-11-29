using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class ILogicProgramSpecialProcessOperation_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ILogicProgramSpecialProcessOperation_Union)typeId switch
		{
			ILogicProgramSpecialProcessOperation_Union.ILogicProgramSpecialProcessOperation => ILogicProgramSpecialProcessOperationVerify.Verify(verifier, tablePos), 
			ILogicProgramSpecialProcessOperation_Union.IDisableUro => IDisableUroVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
