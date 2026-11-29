using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ITransitionPopupStyle_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITransitionPopupStyle_Union)typeId switch
		{
			ITransitionPopupStyle_Union.ITransitionPopupStyle => ITransitionPopupStyleVerify.Verify(verifier, tablePos), 
			ITransitionPopupStyle_Union.ITransitionPopupLeftTopTip => ITransitionPopupLeftTopTipVerify.Verify(verifier, tablePos), 
			ITransitionPopupStyle_Union.ITransitionPopupLeftBottomTransition => ITransitionPopupLeftBottomTransitionVerify.Verify(verifier, tablePos), 
			ITransitionPopupStyle_Union.ITransitionPopupArtText => ITransitionPopupArtTextVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
