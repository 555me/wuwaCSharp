using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class THeadStyleVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (THeadStyle)typeId switch
		{
			THeadStyle.IHeadStyleMonsterDisplay => IHeadStyleMonsterDisplayVerify.Verify(verifier, tablePos), 
			THeadStyle.IHeadStyleNormal => IHeadStyleNormalVerify.Verify(verifier, tablePos), 
			THeadStyle.IHeadStyleVoiceOnly => IHeadStyleVoiceOnlyVerify.Verify(verifier, tablePos), 
			THeadStyle.IHeadStyleWarning => IHeadStyleWarningVerify.Verify(verifier, tablePos), 
			THeadStyle.IHeadStyleWeakSignal => IHeadStyleWeakSignalVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
