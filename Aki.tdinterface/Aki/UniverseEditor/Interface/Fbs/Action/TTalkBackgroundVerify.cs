using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TTalkBackgroundVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TTalkBackground)typeId switch
		{
			TTalkBackground.ITalkBackgroundClean => ITalkBackgroundCleanVerify.Verify(verifier, tablePos), 
			TTalkBackground.ITalkBackgroundIcon => ITalkBackgroundIconVerify.Verify(verifier, tablePos), 
			TTalkBackground.ITalkBackgroundImage => ITalkBackgroundImageVerify.Verify(verifier, tablePos), 
			TTalkBackground.ITalkBackgroundImageByMcGender => ITalkBackgroundImageByMcGenderVerify.Verify(verifier, tablePos), 
			TTalkBackground.ITalkBackgroundSpineImage => ITalkBackgroundSpineImageVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
