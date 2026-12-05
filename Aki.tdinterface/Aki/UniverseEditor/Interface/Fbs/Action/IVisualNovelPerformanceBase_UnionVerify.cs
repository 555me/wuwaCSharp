using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IVisualNovelPerformanceBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IVisualNovelPerformanceBase_Union)typeId switch
		{
			IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceBase => IVisualNovelPerformanceBaseVerify.Verify(verifier, tablePos), 
			IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceEnter => IVisualNovelPerformanceEnterVerify.Verify(verifier, tablePos), 
			IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceExit => IVisualNovelPerformanceExitVerify.Verify(verifier, tablePos), 
			IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceMove => IVisualNovelPerformanceMoveVerify.Verify(verifier, tablePos), 
			IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceModifyRole => IVisualNovelPerformanceModifyRoleVerify.Verify(verifier, tablePos), 
			IVisualNovelPerformanceBase_Union.IVisualNovelPerformancePortraitEffect => IVisualNovelPerformancePortraitEffectVerify.Verify(verifier, tablePos), 
			IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceBackgroundMove => IVisualNovelPerformanceBackgroundMoveVerify.Verify(verifier, tablePos), 
			IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceCgMove => IVisualNovelPerformanceCgMoveVerify.Verify(verifier, tablePos), 
			IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceEnterBlackScreen => IVisualNovelPerformanceEnterBlackScreenVerify.Verify(verifier, tablePos), 
			IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceLeaveBlackScreen => IVisualNovelPerformanceLeaveBlackScreenVerify.Verify(verifier, tablePos), 
			IVisualNovelPerformanceBase_Union.IVisualNovelPerformancePlayScreenEffect => IVisualNovelPerformancePlayScreenEffectVerify.Verify(verifier, tablePos), 
			IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceStopScreenEffect => IVisualNovelPerformanceStopScreenEffectVerify.Verify(verifier, tablePos), 
			IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceSendAudioEvent => IVisualNovelPerformanceSendAudioEventVerify.Verify(verifier, tablePos), 
			IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceSwitchAudioState => IVisualNovelPerformanceSwitchAudioStateVerify.Verify(verifier, tablePos), 
			IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceTransition => IVisualNovelPerformanceTransitionVerify.Verify(verifier, tablePos), 
			IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceRoleIntroduction => IVisualNovelPerformanceRoleIntroductionVerify.Verify(verifier, tablePos), 
			IVisualNovelPerformanceBase_Union.IVisualNovelPerformanceActivityAction => IVisualNovelPerformanceActivityActionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
