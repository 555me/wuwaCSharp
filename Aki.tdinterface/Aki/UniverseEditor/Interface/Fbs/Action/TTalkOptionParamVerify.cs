using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TTalkOptionParamVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TTalkOptionParam)typeId switch
		{
			TTalkOptionParam.ITalkOptionPhoneMessageEmoji => ITalkOptionPhoneMessageEmojiVerify.Verify(verifier, tablePos), 
			TTalkOptionParam.ITalkOptionQteFailed => ITalkOptionQteFailedVerify.Verify(verifier, tablePos), 
			TTalkOptionParam.ITalkOptionQteFailedDelayExec => ITalkOptionQteFailedDelayExecVerify.Verify(verifier, tablePos), 
			TTalkOptionParam.ITalkOptionQteSucceed => ITalkOptionQteSucceedVerify.Verify(verifier, tablePos), 
			TTalkOptionParam.ITalkOptionQteSucceedDelayExec => ITalkOptionQteSucceedDelayExecVerify.Verify(verifier, tablePos), 
			TTalkOptionParam.ITalkOptionRogueRandomEvent => ITalkOptionRogueRandomEventVerify.Verify(verifier, tablePos), 
			TTalkOptionParam.ITalkOptionVisualNovel => ITalkOptionVisualNovelVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
