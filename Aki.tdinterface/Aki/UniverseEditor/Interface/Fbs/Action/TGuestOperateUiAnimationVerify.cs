using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TGuestOperateUiAnimationVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TGuestOperateUiAnimation)typeId switch
		{
			TGuestOperateUiAnimation.IPlayGuestUiAnimation => IPlayGuestUiAnimationVerify.Verify(verifier, tablePos), 
			TGuestOperateUiAnimation.IStopGuestUiAnimation => IStopGuestUiAnimationVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
