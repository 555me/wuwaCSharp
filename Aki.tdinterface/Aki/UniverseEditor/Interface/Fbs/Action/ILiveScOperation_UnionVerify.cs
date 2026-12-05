using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ILiveScOperation_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ILiveScOperation_Union)typeId switch
		{
			ILiveScOperation_Union.ILiveScOperation => ILiveScOperationVerify.Verify(verifier, tablePos), 
			ILiveScOperation_Union.ILiveSendScConfig => ILiveSendScConfigVerify.Verify(verifier, tablePos), 
			ILiveScOperation_Union.ILiveClearScConfig => ILiveClearScConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
