using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TLiveUiConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TLiveUiConfig)typeId switch
		{
			TLiveUiConfig.ILiveUiFinishConfig => ILiveUiFinishConfigVerify.Verify(verifier, tablePos), 
			TLiveUiConfig.ILiveUiHideConfig => ILiveUiHideConfigVerify.Verify(verifier, tablePos), 
			TLiveUiConfig.ILiveUiPauseConfig => ILiveUiPauseConfigVerify.Verify(verifier, tablePos), 
			TLiveUiConfig.ILiveUiResumeConfig => ILiveUiResumeConfigVerify.Verify(verifier, tablePos), 
			TLiveUiConfig.ILiveUiShowConfig => ILiveUiShowConfigVerify.Verify(verifier, tablePos), 
			TLiveUiConfig.ILiveUiStartConfig => ILiveUiStartConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
