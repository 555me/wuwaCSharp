using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IHeadStyle_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IHeadStyle_Union)typeId switch
		{
			IHeadStyle_Union.IHeadStyle => IHeadStyleVerify.Verify(verifier, tablePos), 
			IHeadStyle_Union.IHeadStyleNormal => IHeadStyleNormalVerify.Verify(verifier, tablePos), 
			IHeadStyle_Union.IHeadStyleVoiceOnly => IHeadStyleVoiceOnlyVerify.Verify(verifier, tablePos), 
			IHeadStyle_Union.IHeadStyleWeakSignal => IHeadStyleWeakSignalVerify.Verify(verifier, tablePos), 
			IHeadStyle_Union.IHeadStyleWarning => IHeadStyleWarningVerify.Verify(verifier, tablePos), 
			IHeadStyle_Union.IHeadStyleMonsterDisplay => IHeadStyleMonsterDisplayVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
