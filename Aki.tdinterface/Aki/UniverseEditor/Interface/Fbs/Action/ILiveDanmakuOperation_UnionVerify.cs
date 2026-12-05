using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ILiveDanmakuOperation_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ILiveDanmakuOperation_Union)typeId switch
		{
			ILiveDanmakuOperation_Union.ILiveDanmakuOperation => ILiveDanmakuOperationVerify.Verify(verifier, tablePos), 
			ILiveDanmakuOperation_Union.ILiveLoadDanmakuConfig => ILiveLoadDanmakuConfigVerify.Verify(verifier, tablePos), 
			ILiveDanmakuOperation_Union.ILiveUnloadDanmakuConfig => ILiveUnloadDanmakuConfigVerify.Verify(verifier, tablePos), 
			ILiveDanmakuOperation_Union.ILiveStartInteractDanmakuConfig => ILiveStartInteractDanmakuConfigVerify.Verify(verifier, tablePos), 
			ILiveDanmakuOperation_Union.ILiveStopInteractDanmakuConfig => ILiveStopInteractDanmakuConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
