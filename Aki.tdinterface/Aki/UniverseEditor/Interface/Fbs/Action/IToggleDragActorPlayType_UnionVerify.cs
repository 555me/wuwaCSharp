using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IToggleDragActorPlayType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IToggleDragActorPlayType_Union)typeId switch
		{
			IToggleDragActorPlayType_Union.IToggleDragActorPlayType => IToggleDragActorPlayTypeVerify.Verify(verifier, tablePos), 
			IToggleDragActorPlayType_Union.IToggleDragActorPlayEnable => IToggleDragActorPlayEnableVerify.Verify(verifier, tablePos), 
			IToggleDragActorPlayType_Union.IToggleDragActorPlayDisable => IToggleDragActorPlayDisableVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
