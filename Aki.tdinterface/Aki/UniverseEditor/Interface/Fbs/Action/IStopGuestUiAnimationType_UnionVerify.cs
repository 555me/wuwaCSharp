using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IStopGuestUiAnimationType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IStopGuestUiAnimationType_Union)typeId switch
		{
			IStopGuestUiAnimationType_Union.IStopGuestUiAnimationType => IStopGuestUiAnimationTypeVerify.Verify(verifier, tablePos), 
			IStopGuestUiAnimationType_Union.IStopGuestCartethyia => IStopGuestCartethyiaVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
