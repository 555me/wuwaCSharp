using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TInformationViewVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TInformationView)typeId switch
		{
			TInformationView.IBossRushBuffInfoView => IBossRushBuffInfoViewVerify.Verify(verifier, tablePos), 
			TInformationView.IDangoAbyssInformationView => IDangoAbyssInformationViewVerify.Verify(verifier, tablePos), 
			TInformationView.ILevelPlayInformationView => ILevelPlayInformationViewVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
