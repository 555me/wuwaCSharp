using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TFocusOnMapMarkTypeConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TFocusOnMapMarkTypeConfig)typeId switch
		{
			TFocusOnMapMarkTypeConfig.IFocusOnCustomMapMark => IFocusOnCustomMapMarkVerify.Verify(verifier, tablePos), 
			TFocusOnMapMarkTypeConfig.IFocusOnQuestMapMark => IFocusOnQuestMapMarkVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
