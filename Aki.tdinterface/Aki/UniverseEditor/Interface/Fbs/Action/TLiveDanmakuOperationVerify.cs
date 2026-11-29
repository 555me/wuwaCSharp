using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TLiveDanmakuOperationVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TLiveDanmakuOperation)typeId switch
		{
			TLiveDanmakuOperation.ILiveLoadDanmakuConfig => ILiveLoadDanmakuConfigVerify.Verify(verifier, tablePos), 
			TLiveDanmakuOperation.ILiveStartInteractDanmakuConfig => ILiveStartInteractDanmakuConfigVerify.Verify(verifier, tablePos), 
			TLiveDanmakuOperation.ILiveStopInteractDanmakuConfig => ILiveStopInteractDanmakuConfigVerify.Verify(verifier, tablePos), 
			TLiveDanmakuOperation.ILiveUnloadDanmakuConfig => ILiveUnloadDanmakuConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
