using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IEventTypeConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IEventTypeConfig_Union)typeId switch
		{
			IEventTypeConfig_Union.IEventTypeConfig => IEventTypeConfigVerify.Verify(verifier, tablePos), 
			IEventTypeConfig_Union.ICommonEventVarValueChange => ICommonEventVarValueChangeVerify.Verify(verifier, tablePos), 
			IEventTypeConfig_Union.ICommonEventEntityStateChange => ICommonEventEntityStateChangeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
