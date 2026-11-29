using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ITimeScheduleNpcSource_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITimeScheduleNpcSource_Union)typeId switch
		{
			ITimeScheduleNpcSource_Union.ITimeScheduleNpcSource => ITimeScheduleNpcSourceVerify.Verify(verifier, tablePos), 
			ITimeScheduleNpcSource_Union.ITimeScheduleEntityTemplateNpcSource => ITimeScheduleEntityTemplateNpcSourceVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
