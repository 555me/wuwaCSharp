using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IPlayGuestUiAnimationType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPlayGuestUiAnimationType_Union)typeId switch
		{
			IPlayGuestUiAnimationType_Union.IPlayGuestUiAnimationType => IPlayGuestUiAnimationTypeVerify.Verify(verifier, tablePos), 
			IPlayGuestUiAnimationType_Union.IPlayGuestCartethyia => IPlayGuestCartethyiaVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
