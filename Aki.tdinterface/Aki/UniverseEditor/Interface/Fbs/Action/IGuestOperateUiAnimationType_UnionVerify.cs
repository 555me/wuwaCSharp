using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IGuestOperateUiAnimationType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IGuestOperateUiAnimationType_Union)typeId switch
		{
			IGuestOperateUiAnimationType_Union.IGuestOperateUiAnimationType => IGuestOperateUiAnimationTypeVerify.Verify(verifier, tablePos), 
			IGuestOperateUiAnimationType_Union.IPlayGuestUiAnimation => IPlayGuestUiAnimationVerify.Verify(verifier, tablePos), 
			IGuestOperateUiAnimationType_Union.IStopGuestUiAnimation => IStopGuestUiAnimationVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
