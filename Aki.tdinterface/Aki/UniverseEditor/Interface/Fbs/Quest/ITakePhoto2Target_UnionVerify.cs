using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class ITakePhoto2Target_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITakePhoto2Target_Union)typeId switch
		{
			ITakePhoto2Target_Union.ITakePhoto2Target => ITakePhoto2TargetVerify.Verify(verifier, tablePos), 
			ITakePhoto2Target_Union.ITakePhoto2EntityTarget => ITakePhoto2EntityTargetVerify.Verify(verifier, tablePos), 
			ITakePhoto2Target_Union.ITakePhoto2PhotoTargetEntityTarget => ITakePhoto2PhotoTargetEntityTargetVerify.Verify(verifier, tablePos), 
			ITakePhoto2Target_Union.ITakePhoto2TargetEntityType => ITakePhoto2TargetEntityTypeVerify.Verify(verifier, tablePos), 
			ITakePhoto2Target_Union.ITakePhoto2TaggedActorTarget => ITakePhoto2TaggedActorTargetVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
