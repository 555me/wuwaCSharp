using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TLiveScOperationVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TLiveScOperation)typeId switch
		{
			TLiveScOperation.ILiveClearScConfig => ILiveClearScConfigVerify.Verify(verifier, tablePos), 
			TLiveScOperation.ILiveSendScConfig => ILiveSendScConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
