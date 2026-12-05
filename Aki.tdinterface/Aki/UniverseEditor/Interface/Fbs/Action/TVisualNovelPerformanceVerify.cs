using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TVisualNovelPerformanceVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TVisualNovelPerformance)typeId switch
		{
			TVisualNovelPerformance.IVisualNovelPerformanceActivityAction => IVisualNovelPerformanceActivityActionVerify.Verify(verifier, tablePos), 
			TVisualNovelPerformance.IVisualNovelPerformanceBackgroundMove => IVisualNovelPerformanceBackgroundMoveVerify.Verify(verifier, tablePos), 
			TVisualNovelPerformance.IVisualNovelPerformanceCgMove => IVisualNovelPerformanceCgMoveVerify.Verify(verifier, tablePos), 
			TVisualNovelPerformance.IVisualNovelPerformanceEnter => IVisualNovelPerformanceEnterVerify.Verify(verifier, tablePos), 
			TVisualNovelPerformance.IVisualNovelPerformanceEnterBlackScreen => IVisualNovelPerformanceEnterBlackScreenVerify.Verify(verifier, tablePos), 
			TVisualNovelPerformance.IVisualNovelPerformanceExit => IVisualNovelPerformanceExitVerify.Verify(verifier, tablePos), 
			TVisualNovelPerformance.IVisualNovelPerformanceLeaveBlackScreen => IVisualNovelPerformanceLeaveBlackScreenVerify.Verify(verifier, tablePos), 
			TVisualNovelPerformance.IVisualNovelPerformanceModifyRole => IVisualNovelPerformanceModifyRoleVerify.Verify(verifier, tablePos), 
			TVisualNovelPerformance.IVisualNovelPerformanceMove => IVisualNovelPerformanceMoveVerify.Verify(verifier, tablePos), 
			TVisualNovelPerformance.IVisualNovelPerformancePlayScreenEffect => IVisualNovelPerformancePlayScreenEffectVerify.Verify(verifier, tablePos), 
			TVisualNovelPerformance.IVisualNovelPerformancePortraitEffect => IVisualNovelPerformancePortraitEffectVerify.Verify(verifier, tablePos), 
			TVisualNovelPerformance.IVisualNovelPerformanceRoleIntroduction => IVisualNovelPerformanceRoleIntroductionVerify.Verify(verifier, tablePos), 
			TVisualNovelPerformance.IVisualNovelPerformanceSendAudioEvent => IVisualNovelPerformanceSendAudioEventVerify.Verify(verifier, tablePos), 
			TVisualNovelPerformance.IVisualNovelPerformanceStopScreenEffect => IVisualNovelPerformanceStopScreenEffectVerify.Verify(verifier, tablePos), 
			TVisualNovelPerformance.IVisualNovelPerformanceSwitchAudioState => IVisualNovelPerformanceSwitchAudioStateVerify.Verify(verifier, tablePos), 
			TVisualNovelPerformance.IVisualNovelPerformanceTransition => IVisualNovelPerformanceTransitionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
