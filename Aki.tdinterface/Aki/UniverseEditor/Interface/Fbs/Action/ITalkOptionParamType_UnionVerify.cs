using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ITalkOptionParamType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITalkOptionParamType_Union)typeId switch
		{
			ITalkOptionParamType_Union.ITalkOptionParamType => ITalkOptionParamTypeVerify.Verify(verifier, tablePos), 
			ITalkOptionParamType_Union.ITalkOptionQteSucceed => ITalkOptionQteSucceedVerify.Verify(verifier, tablePos), 
			ITalkOptionParamType_Union.ITalkOptionQteFailed => ITalkOptionQteFailedVerify.Verify(verifier, tablePos), 
			ITalkOptionParamType_Union.ITalkOptionQteSucceedDelayExec => ITalkOptionQteSucceedDelayExecVerify.Verify(verifier, tablePos), 
			ITalkOptionParamType_Union.ITalkOptionQteFailedDelayExec => ITalkOptionQteFailedDelayExecVerify.Verify(verifier, tablePos), 
			ITalkOptionParamType_Union.ITalkOptionRogueRandomEvent => ITalkOptionRogueRandomEventVerify.Verify(verifier, tablePos), 
			ITalkOptionParamType_Union.ITalkOptionPhoneMessageEmoji => ITalkOptionPhoneMessageEmojiVerify.Verify(verifier, tablePos), 
			ITalkOptionParamType_Union.ITalkOptionVisualNovel => ITalkOptionVisualNovelVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
