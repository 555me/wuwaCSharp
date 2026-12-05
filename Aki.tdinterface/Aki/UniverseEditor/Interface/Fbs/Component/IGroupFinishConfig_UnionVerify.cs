using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IGroupFinishConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IGroupFinishConfig_Union)typeId switch
		{
			IGroupFinishConfig_Union.IGroupFinishConfig => IGroupFinishConfigVerify.Verify(verifier, tablePos), 
			IGroupFinishConfig_Union.IGroupFinishSilence => IGroupFinishSilenceVerify.Verify(verifier, tablePos), 
			IGroupFinishConfig_Union.IGroupFinishDestroy => IGroupFinishDestroyVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
