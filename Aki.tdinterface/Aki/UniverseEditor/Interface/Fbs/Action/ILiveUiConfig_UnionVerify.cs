using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ILiveUiConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ILiveUiConfig_Union)typeId switch
		{
			ILiveUiConfig_Union.ILiveUiConfig => ILiveUiConfigVerify.Verify(verifier, tablePos), 
			ILiveUiConfig_Union.ILiveUiFinishConfig => ILiveUiFinishConfigVerify.Verify(verifier, tablePos), 
			ILiveUiConfig_Union.ILiveUiHideConfig => ILiveUiHideConfigVerify.Verify(verifier, tablePos), 
			ILiveUiConfig_Union.ILiveUiPauseConfig => ILiveUiPauseConfigVerify.Verify(verifier, tablePos), 
			ILiveUiConfig_Union.ILiveUiResumeConfig => ILiveUiResumeConfigVerify.Verify(verifier, tablePos), 
			ILiveUiConfig_Union.ILiveUiShowConfig => ILiveUiShowConfigVerify.Verify(verifier, tablePos), 
			ILiveUiConfig_Union.ILiveUiStartConfig => ILiveUiStartConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
