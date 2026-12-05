using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ITimeScheduleRefreshPosition_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITimeScheduleRefreshPosition_Union)typeId switch
		{
			ITimeScheduleRefreshPosition_Union.ITimeScheduleRefreshPosition => ITimeScheduleRefreshPositionVerify.Verify(verifier, tablePos), 
			ITimeScheduleRefreshPosition_Union.ITimeScheduleFixedPositions => ITimeScheduleFixedPositionsVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
