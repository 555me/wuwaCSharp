using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IResumeSystemRewardPopupType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IResumeSystemRewardPopupType_Union)typeId switch
		{
			IResumeSystemRewardPopupType_Union.IResumeSystemRewardPopupType => IResumeSystemRewardPopupTypeVerify.Verify(verifier, tablePos), 
			IResumeSystemRewardPopupType_Union.IResumeGiantDeliveryRewardPopup => IResumeGiantDeliveryRewardPopupVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
