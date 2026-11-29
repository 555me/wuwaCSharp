using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IWarningPreformType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IWarningPreformType_Union)typeId switch
		{
			IWarningPreformType_Union.IWarningPreformType => IWarningPreformTypeVerify.Verify(verifier, tablePos), 
			IWarningPreformType_Union.IWarningPreformFadeInScreen => IWarningPreformFadeInScreenVerify.Verify(verifier, tablePos), 
			IWarningPreformType_Union.IWarningPreformActivateStateRecordEntity => IWarningPreformActivateStateRecordEntityVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
