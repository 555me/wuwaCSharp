using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TChangeTimerVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TChangeTimer)typeId switch
		{
			TChangeTimer.IAddTime => IAddTimeVerify.Verify(verifier, tablePos), 
			TChangeTimer.IReduceTime => IReduceTimeVerify.Verify(verifier, tablePos), 
			TChangeTimer.ISetTime => ISetTimeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
