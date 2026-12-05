using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ITalkBackground_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITalkBackground_Union)typeId switch
		{
			ITalkBackground_Union.ITalkBackground => ITalkBackgroundVerify.Verify(verifier, tablePos), 
			ITalkBackground_Union.ITalkBackgroundClean => ITalkBackgroundCleanVerify.Verify(verifier, tablePos), 
			ITalkBackground_Union.ITalkBackgroundImage => ITalkBackgroundImageVerify.Verify(verifier, tablePos), 
			ITalkBackground_Union.ITalkBackgroundImageByMcGender => ITalkBackgroundImageByMcGenderVerify.Verify(verifier, tablePos), 
			ITalkBackground_Union.ITalkBackgroundSpineImage => ITalkBackgroundSpineImageVerify.Verify(verifier, tablePos), 
			ITalkBackground_Union.ITalkBackgroundIcon => ITalkBackgroundIconVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
