using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ICenterTextShowType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ICenterTextShowType_Union)typeId switch
		{
			ICenterTextShowType_Union.ICenterTextShowType => ICenterTextShowTypeVerify.Verify(verifier, tablePos), 
			ICenterTextShowType_Union.IICenterTextShowAll => IICenterTextShowAllVerify.Verify(verifier, tablePos), 
			ICenterTextShowType_Union.IICenterTextFadeOut => IICenterTextFadeOutVerify.Verify(verifier, tablePos), 
			ICenterTextShowType_Union.IICenterTextTypeWriter => IICenterTextTypeWriterVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
