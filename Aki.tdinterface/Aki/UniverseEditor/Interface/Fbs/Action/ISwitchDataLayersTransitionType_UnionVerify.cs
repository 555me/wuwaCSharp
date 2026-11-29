using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISwitchDataLayersTransitionType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISwitchDataLayersTransitionType_Union)typeId switch
		{
			ISwitchDataLayersTransitionType_Union.ISwitchDataLayersTransitionType => ISwitchDataLayersTransitionTypeVerify.Verify(verifier, tablePos), 
			ISwitchDataLayersTransitionType_Union.ISwitchDataLayersTransitionWithSequence => ISwitchDataLayersTransitionWithSequenceVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
