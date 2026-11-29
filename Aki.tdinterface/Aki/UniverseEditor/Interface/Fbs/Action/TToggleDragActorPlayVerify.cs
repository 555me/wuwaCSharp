using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TToggleDragActorPlayVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TToggleDragActorPlay)typeId switch
		{
			TToggleDragActorPlay.IToggleDragActorPlayDisable => IToggleDragActorPlayDisableVerify.Verify(verifier, tablePos), 
			TToggleDragActorPlay.IToggleDragActorPlayEnable => IToggleDragActorPlayEnableVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
