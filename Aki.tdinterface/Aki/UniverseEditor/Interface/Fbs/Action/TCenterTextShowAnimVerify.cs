using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TCenterTextShowAnimVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TCenterTextShowAnim)typeId switch
		{
			TCenterTextShowAnim.IICenterTextFadeOut => IICenterTextFadeOutVerify.Verify(verifier, tablePos), 
			TCenterTextShowAnim.IICenterTextShowAll => IICenterTextShowAllVerify.Verify(verifier, tablePos), 
			TCenterTextShowAnim.IICenterTextTypeWriter => IICenterTextTypeWriterVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
