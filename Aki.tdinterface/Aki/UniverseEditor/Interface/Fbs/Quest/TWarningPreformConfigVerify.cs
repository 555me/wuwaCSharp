using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TWarningPreformConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TWarningPreformConfig)typeId switch
		{
			TWarningPreformConfig.IWarningPreformActivateStateRecordEntity => IWarningPreformActivateStateRecordEntityVerify.Verify(verifier, tablePos), 
			TWarningPreformConfig.IWarningPreformFadeInScreen => IWarningPreformFadeInScreenVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
