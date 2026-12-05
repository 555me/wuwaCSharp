using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISubPlotModeBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISubPlotModeBase_Union)typeId switch
		{
			ISubPlotModeBase_Union.ISubPlotModeBase => ISubPlotModeBaseVerify.Verify(verifier, tablePos), 
			ISubPlotModeBase_Union.ISubPlotModePromptWithProfilePic => ISubPlotModePromptWithProfilePicVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
