using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IChangeTimerType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IChangeTimerType_Union)typeId switch
		{
			IChangeTimerType_Union.IChangeTimerType => IChangeTimerTypeVerify.Verify(verifier, tablePos), 
			IChangeTimerType_Union.IAddTime => IAddTimeVerify.Verify(verifier, tablePos), 
			IChangeTimerType_Union.IReduceTime => IReduceTimeVerify.Verify(verifier, tablePos), 
			IChangeTimerType_Union.ISetTime => ISetTimeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
