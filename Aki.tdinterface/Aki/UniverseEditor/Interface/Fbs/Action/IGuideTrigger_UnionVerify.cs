using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IGuideTrigger_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IGuideTrigger_Union)typeId switch
		{
			IGuideTrigger_Union.IGuideTrigger => IGuideTriggerVerify.Verify(verifier, tablePos), 
			IGuideTrigger_Union.ICompleteGuide => ICompleteGuideVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
