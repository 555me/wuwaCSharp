using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IFocusOnMapMark_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IFocusOnMapMark_Union)typeId switch
		{
			IFocusOnMapMark_Union.IFocusOnMapMark => IFocusOnMapMarkVerify.Verify(verifier, tablePos), 
			IFocusOnMapMark_Union.IFocusOnCustomMapMark => IFocusOnCustomMapMarkVerify.Verify(verifier, tablePos), 
			IFocusOnMapMark_Union.IFocusOnQuestMapMark => IFocusOnQuestMapMarkVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
