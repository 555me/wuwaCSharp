using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IPlotModeUiStyleBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPlotModeUiStyleBase_Union)typeId switch
		{
			IPlotModeUiStyleBase_Union.IPlotModeUiStyleBase => IPlotModeUiStyleBaseVerify.Verify(verifier, tablePos), 
			IPlotModeUiStyleBase_Union.IPlotModeUiStyleLevelD => IPlotModeUiStyleLevelDVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
