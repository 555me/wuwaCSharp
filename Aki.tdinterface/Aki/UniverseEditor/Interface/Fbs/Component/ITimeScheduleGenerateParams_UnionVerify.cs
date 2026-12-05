using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ITimeScheduleGenerateParams_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITimeScheduleGenerateParams_Union)typeId switch
		{
			ITimeScheduleGenerateParams_Union.ITimeScheduleGenerateParams => ITimeScheduleGenerateParamsVerify.Verify(verifier, tablePos), 
			ITimeScheduleGenerateParams_Union.ITimeScheduleFixedIntervalRefresh => ITimeScheduleFixedIntervalRefreshVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
