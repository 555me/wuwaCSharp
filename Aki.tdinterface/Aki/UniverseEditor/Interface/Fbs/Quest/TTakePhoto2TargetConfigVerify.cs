using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TTakePhoto2TargetConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TTakePhoto2TargetConfig)typeId switch
		{
			TTakePhoto2TargetConfig.ITakePhoto2EntityTarget => ITakePhoto2EntityTargetVerify.Verify(verifier, tablePos), 
			TTakePhoto2TargetConfig.ITakePhoto2PhotoTargetEntityTarget => ITakePhoto2PhotoTargetEntityTargetVerify.Verify(verifier, tablePos), 
			TTakePhoto2TargetConfig.ITakePhoto2TaggedActorTarget => ITakePhoto2TaggedActorTargetVerify.Verify(verifier, tablePos), 
			TTakePhoto2TargetConfig.ITakePhoto2TargetEntityType => ITakePhoto2TargetEntityTypeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
