using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ITransitionPopupArtTextTypeBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITransitionPopupArtTextTypeBase_Union)typeId switch
		{
			ITransitionPopupArtTextTypeBase_Union.ITransitionPopupArtTextTypeBase => ITransitionPopupArtTextTypeBaseVerify.Verify(verifier, tablePos), 
			ITransitionPopupArtTextTypeBase_Union.ITransitionPopupYuanChengArtText => ITransitionPopupYuanChengArtTextVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
