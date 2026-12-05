using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TLiveInteractDanmakuTriggerVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TLiveInteractDanmakuTrigger)typeId switch
		{
			TLiveInteractDanmakuTrigger.ILiveInteractDanmakuTriggerBattleEvent => ILiveInteractDanmakuTriggerBattleEventVerify.Verify(verifier, tablePos), 
			TLiveInteractDanmakuTrigger.ILiveInteractDanmakuTriggerSkillGenre => ILiveInteractDanmakuTriggerSkillGenreVerify.Verify(verifier, tablePos), 
			TLiveInteractDanmakuTrigger.ILiveInteractDanmakuTriggerSkillId => ILiveInteractDanmakuTriggerSkillIdVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
