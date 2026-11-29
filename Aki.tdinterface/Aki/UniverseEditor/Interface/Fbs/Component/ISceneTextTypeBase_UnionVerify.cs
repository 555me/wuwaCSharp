using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ISceneTextTypeBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISceneTextTypeBase_Union)typeId switch
		{
			ISceneTextTypeBase_Union.ISceneTextTypeBase => ISceneTextTypeBaseVerify.Verify(verifier, tablePos), 
			ISceneTextTypeBase_Union.ISceneTextSubtitleWithVoice => ISceneTextSubtitleWithVoiceVerify.Verify(verifier, tablePos), 
			ISceneTextTypeBase_Union.ISceneTextGuideUi => ISceneTextGuideUiVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
