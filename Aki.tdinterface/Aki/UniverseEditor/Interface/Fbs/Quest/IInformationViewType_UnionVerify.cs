using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IInformationViewType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IInformationViewType_Union)typeId switch
		{
			IInformationViewType_Union.IInformationViewType => IInformationViewTypeVerify.Verify(verifier, tablePos), 
			IInformationViewType_Union.ILevelPlayInformationView => ILevelPlayInformationViewVerify.Verify(verifier, tablePos), 
			IInformationViewType_Union.IBossRushBuffInfoView => IBossRushBuffInfoViewVerify.Verify(verifier, tablePos), 
			IInformationViewType_Union.IDangoAbyssInformationView => IDangoAbyssInformationViewVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
