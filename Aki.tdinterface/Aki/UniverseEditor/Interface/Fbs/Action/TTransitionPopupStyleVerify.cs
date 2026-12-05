using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TTransitionPopupStyleVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TTransitionPopupStyle)typeId switch
		{
			TTransitionPopupStyle.ITransitionPopupArtText => ITransitionPopupArtTextVerify.Verify(verifier, tablePos), 
			TTransitionPopupStyle.ITransitionPopupLeftBottomTransition => ITransitionPopupLeftBottomTransitionVerify.Verify(verifier, tablePos), 
			TTransitionPopupStyle.ITransitionPopupLeftTopTip => ITransitionPopupLeftTopTipVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
