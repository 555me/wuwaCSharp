using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TGroupFinishConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TGroupFinishConfig)typeId switch
		{
			TGroupFinishConfig.IGroupFinishDestroy => IGroupFinishDestroyVerify.Verify(verifier, tablePos), 
			TGroupFinishConfig.IGroupFinishSilence => IGroupFinishSilenceVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
