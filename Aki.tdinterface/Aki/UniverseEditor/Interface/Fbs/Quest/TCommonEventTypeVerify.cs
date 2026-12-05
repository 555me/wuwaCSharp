using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TCommonEventTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TCommonEventType)typeId switch
		{
			TCommonEventType.ICommonEventEntityStateChange => ICommonEventEntityStateChangeVerify.Verify(verifier, tablePos), 
			TCommonEventType.ICommonEventVarValueChange => ICommonEventVarValueChangeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
