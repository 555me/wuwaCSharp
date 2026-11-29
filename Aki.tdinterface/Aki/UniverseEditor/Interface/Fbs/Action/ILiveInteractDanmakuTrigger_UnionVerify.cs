using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ILiveInteractDanmakuTrigger_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ILiveInteractDanmakuTrigger_Union)typeId switch
		{
			ILiveInteractDanmakuTrigger_Union.ILiveInteractDanmakuTrigger => ILiveInteractDanmakuTriggerVerify.Verify(verifier, tablePos), 
			ILiveInteractDanmakuTrigger_Union.ILiveInteractDanmakuTriggerSkillGenre => ILiveInteractDanmakuTriggerSkillGenreVerify.Verify(verifier, tablePos), 
			ILiveInteractDanmakuTrigger_Union.ILiveInteractDanmakuTriggerSkillId => ILiveInteractDanmakuTriggerSkillIdVerify.Verify(verifier, tablePos), 
			ILiveInteractDanmakuTrigger_Union.ILiveInteractDanmakuTriggerBattleEvent => ILiveInteractDanmakuTriggerBattleEventVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
